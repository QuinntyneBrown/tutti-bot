// Keeps the Effort and Completion % cells of docs/journeys.md in step with docs/issues/.
//
//   node tools/journeys.mjs            rewrite the table from the working tree
//   node tools/journeys.mjs --staged   rewrite it from what is being committed, and stage it (the Git hooks)
//   node tools/journeys.mjs --committed  after `git merge` or `git am`, put the new table into that commit
//   node tools/journeys.mjs --check    only check the table and the issues
//
// Effort is the sum of a journey's work items, epics excepted. Completion is completed effort divided by
// that sum, rounded down. A journey without work items keeps its effort and shows 0%.
import { execFileSync, spawnSync } from 'node:child_process';
import { readdir, readFile, writeFile } from 'node:fs/promises';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const TABLE = 'docs/journeys.md';
const ISSUES = 'docs/issues';
const HEADER = ['Name', 'Description', 'Effort', 'Completion %'];
const MAX_WORDS = 12;
const ISSUE_FILE = /^\d+-.*\.md$/;
// Efforts are added as whole thousandths of a day, so that no sum loses a percent to floating point.
const SCALE = 1000;

/** The meta lines of one issue. */
export function parseIssue(name, text) {
  const field = (label) => new RegExp(`^\\*\\*${label}:\\*\\*[ \\t]*(.*?)[ \\t]*\\r?$`, 'm').exec(text)?.[1] ?? '';
  return { name, status: field('Status'), type: field('Type'), journey: field('Journey'), effort: field('Effort') };
}

function cells(line) {
  if (!line.startsWith('|') || !line.endsWith('|')) throw new Error(`${TABLE} (journeys) holds one table and nothing else; found: ${line}`);
  return line.slice(1, -1).split(/(?<!\\)\|/).map((cell) => cell.trim());
}

function parseTable(markdown) {
  const lines = markdown.replace(/\r\n/g, '\n').replace(/\n$/, '').split('\n');
  const [header, separator, ...rest] = lines;
  if (!header || cells(header).join('|') !== HEADER.join('|')) {
    throw new Error(`${TABLE} (journeys) must start with the header | ${HEADER.join(' | ')} |`);
  }
  if (!separator || !cells(separator).every((cell) => /^:?-+:?$/.test(cell)) || cells(separator).length !== HEADER.length) {
    throw new Error(`${TABLE} (journeys) has no table separator under its header`);
  }
  const names = new Set();
  const rows = rest.map((line) => {
    const row = cells(line);
    if (row.length !== HEADER.length || !row[0]) throw new Error(`${TABLE} (journeys): a row needs ${HEADER.length} cells: ${line}`);
    const words = row[1].split(/\s+/).filter(Boolean).length;
    if (words > MAX_WORDS) throw new Error(`${TABLE} (journeys): "${row[0]}" is described in ${words} words; at most ${MAX_WORDS}`);
    if (names.has(row[0])) throw new Error(`${TABLE} (journeys) names "${row[0]}" twice`);
    names.add(row[0]);
    return row;
  });
  return { header, separator, rows, names };
}

function totals(issues, names) {
  const sums = new Map();
  for (const issue of issues) {
    if (issue.type === 'Epic') continue;
    const fail = (why) => new Error(`${ISSUES}/${issue.name}: ${why}`);
    if (!['Open', 'Completed'].includes(issue.status)) throw fail(`Status must be Open or Completed, not "${issue.status}"`);
    if (!names.has(issue.journey)) throw fail(`unknown journey "${issue.journey}"`);
    const days = /^(\d+(?:\.\d{1,3})?)(?: ?d)?$/.exec(issue.effort);
    if (!days) throw fail(`Effort must be a number of days, not "${issue.effort}"`);
    const thousandths = Math.round(Number(days[1]) * SCALE);
    const sum = sums.get(issue.journey) ?? { total: 0, done: 0 };
    sum.total += thousandths;
    if (issue.status === 'Completed') sum.done += thousandths;
    sums.set(issue.journey, sum);
  }
  return sums;
}

/** The table with its Effort and Completion % cells rewritten. Everything else stays. */
export function updateTable(markdown, issues) {
  const { header, separator, rows, names } = parseTable(markdown);
  const sums = totals(issues, names);
  const body = rows.map(([name, description, effort]) => {
    const sum = sums.get(name);
    const days = sum ? `${sum.total / SCALE} d` : effort;
    const percent = sum?.total ? Math.floor((sum.done * 100) / sum.total) : 0;
    return `| ${name} | ${description} | ${days} | ${percent}% |`;
  });
  return [header, separator, ...body, ''].join('\n');
}

async function fromFiles(root) {
  const names = (await readdir(path.join(root, ISSUES))).filter((name) => ISSUE_FILE.test(name)).sort();
  return Promise.all(names.map(async (name) => parseIssue(name, await readFile(path.join(root, ISSUES, name), 'utf8'))));
}

const git = (root, args, input) =>
  execFileSync('git', args, { cwd: root, input, encoding: 'utf8', maxBuffer: 64 * 1024 * 1024 });

/** Rewrites the staged table from the staged issues, and the working copy's cells to match. */
async function updateStaged(root) {
  const listed = git(root, ['ls-files', '-z', '--', ISSUES]).split('\0').filter(Boolean);
  const issues = listed
    .filter((file) => ISSUE_FILE.test(path.posix.basename(file)) && path.posix.dirname(file) === ISSUES)
    .map((file) => parseIssue(path.posix.basename(file), git(root, ['cat-file', 'blob', `:${file}`])));
  const staged = git(root, ['cat-file', 'blob', `:${TABLE}`]);
  const updated = updateTable(staged, issues);
  if (updated === staged) return;
  const blob = git(root, ['hash-object', '-w', '--stdin', '--path', TABLE], updated).trim();
  git(root, ['update-index', '--cacheinfo', `100644,${blob},${TABLE}`]);
  const file = path.join(root, TABLE);
  const working = await readFile(file, 'utf8');
  // Unstaged edits stay: only the two computed cells move into the working copy.
  await writeFile(file, working.replace(/\r\n/g, '\n') === staged ? updated : updateTable(working, issues));
}

/**
 * Git fixes the tree of an automatic merge commit, and of a commit made by `git am`, before any hook can
 * change it. The table is put into that commit afterwards. Only a commit that Git has just made is replaced,
 * never a fast-forwarded one.
 */
async function updateCommitted(root) {
  const how = git(root, ['reflog', '-1', '--format=%gs']);
  if (!how.includes('Merge made by') && !/^am\b/.test(how)) return;
  await updateStaged(root);
  const tree = git(root, ['write-tree']).trim();
  if (tree === git(root, ['rev-parse', 'HEAD^{tree}']).trim()) return;
  const [head, ...parents] = git(root, ['rev-list', '--parents', '-n', '1', 'HEAD']).trim().split(' ');
  const [name, email, date, message] = git(root, ['log', '-1', '--format=%an%x00%ae%x00%aD%x00%B']).split('\0');
  const sign = spawnSync('git', ['config', '--bool', 'commit.gpgsign'], { cwd: root, encoding: 'utf8' });
  const commit = execFileSync('git', ['commit-tree', tree, ...parents.flatMap((parent) => ['-p', parent]),
    ...(sign.stdout.trim() === 'true' ? ['-S'] : []), '-F', '-'], {
    cwd: root,
    input: message,
    encoding: 'utf8',
    env: { ...process.env, GIT_AUTHOR_NAME: name, GIT_AUTHOR_EMAIL: email, GIT_AUTHOR_DATE: date },
  }).trim();
  git(root, ['update-ref', '-m', 'journeys: update the table', 'HEAD', commit, head]);
}

async function main(args) {
  const root = process.cwd();
  if (args[0] === '--staged') return updateStaged(root);
  if (args[0] === '--committed') return updateCommitted(root);
  const file = path.join(root, TABLE);
  const markdown = await readFile(file, 'utf8');
  const updated = updateTable(markdown, await fromFiles(root));
  if (args[0] !== '--check' && updated !== markdown) await writeFile(file, updated);
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  main(process.argv.slice(2)).catch((error) => {
    console.error(error.message);
    process.exit(1);
  });
}
