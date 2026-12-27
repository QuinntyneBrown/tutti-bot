// The journeys script and the hooks that run it, over synthetic documents in temporary folders.
import assert from 'node:assert/strict';
import { execFileSync } from 'node:child_process';
import { cp, mkdir, mkdtemp, readFile, rm, writeFile } from 'node:fs/promises';
import { tmpdir } from 'node:os';
import path from 'node:path';
import test from 'node:test';
import { fileURLToPath } from 'node:url';
import { parseIssue, updateTable } from '../journeys.mjs';

const repo = fileURLToPath(new URL('../..', import.meta.url));

const table = (...rows) =>
  ['| Name | Description | Effort | Completion % |', '|---|---|---|---|', ...rows, ''].join('\n');
const issue = ({ journey = 'Ask for work', effort = '1', status = 'Open', type = 'Slice' } = {}) =>
  `# 001 Synthetic\n\n**Status:** ${status}\n\n**Type:** ${type}\n\n**Journey:** ${journey}\n\n**Effort:** ${effort}\n`;
const parsed = (...options) => options.map((o, i) => parseIssue(`${i}.md`, issue(o)));

const start = table(
  '| Ask for work | Send a message. | 15.5 d | 0% |',
  '| Approve an action | Read it, then approve. | 5 d | 40% |',
);

test('effort is the sum and completion is completed over total, rounded down', () => {
  const issues = parsed({ effort: '2', status: 'Completed' }, { effort: '0.5' }, { effort: '0.5' });
  assert.equal(updateTable(start, issues), table(
    '| Ask for work | Send a message. | 3 d | 66% |',
    '| Approve an action | Read it, then approve. | 5 d | 0% |',
  ));
});

test('100% means every issue is completed', () => {
  const almost = parsed({ effort: '999', status: 'Completed' }, { effort: '0.1' });
  assert.match(updateTable(start, almost), /\| 999\.1 d \| 99% \|/);
  const all = parsed({ effort: '0.1', status: 'Completed' }, { effort: '0.2', status: 'Completed' });
  assert.match(updateTable(start, all), /\| 0\.3 d \| 100% \|/);
});

test('exact decimals do not lose a percent to floating point', () => {
  const issues = parsed({ effort: '0.29', status: 'Completed' }, { effort: '0.71' });
  assert.match(updateTable(start, issues), /\| 1 d \| 29% \|/);
});

test('epics are not counted', () => {
  const issues = parsed({ type: 'Epic', effort: '40', status: 'Completed' }, { type: 'Bug', effort: '1' });
  assert.match(updateTable(start, issues), /\| 1 d \| 0% \|/);
});

test('a journey without issues keeps its effort and shows 0%', () => {
  assert.match(updateTable(start, []), /\| Approve an action \| Read it, then approve\. \| 5 d \| 0% \|/);
});

test('an unknown journey name fails', () => {
  assert.throws(() => updateTable(start, parsed({ journey: 'Fly away' })), /unknown journey "Fly away"/);
});

test('a description over 12 words fails', () => {
  const long = table(`| Ask for work | ${'word '.repeat(13).trim()} | 1 d | 0% |`);
  assert.throws(() => updateTable(long, []), /13 words/);
  assert.doesNotThrow(() => updateTable(table(`| A | ${'word '.repeat(12).trim()} | 1 d | 0% |`), []));
});

test('anything besides one table fails', () => {
  for (const bad of [
    `# Journeys\n\n${start}`, `${start}\nA note.\n`, `${start}\n${start}`, start.replace('Effort |', 'Days |'),
    table('| Ask for work | Two cells. |'), table('| A | b | 1 d | 0% |', '| A | c | 1 d | 0% |'), '',
  ]) {
    assert.throws(() => updateTable(bad, []), /journeys/, JSON.stringify(bad));
  }
});

test('an issue without a journey, effort or known status fails', () => {
  for (const text of [
    issue().replace(/\*\*Journey.*\n/, ''), issue({ effort: 'soon' }), issue({ status: 'Doing' }),
    issue().replace(/\*\*Status.*\n/, ''),
  ]) {
    assert.throws(() => updateTable(start, [parseIssue('007.md', text)]), /007\.md/);
  }
});

test('the repository documents are valid', async () => {
  execFileSync(process.execPath, [path.join(repo, 'tools/journeys.mjs'), '--check'], { cwd: repo });
});

/** A throwaway repository holding only the script, the hooks and synthetic documents. */
async function scratch() {
  const root = await mkdtemp(path.join(tmpdir(), 'tutti-bot-hook-'));
  const env = { ...process.env, GIT_CONFIG_NOSYSTEM: '1', GIT_CONFIG_GLOBAL: path.join(root, 'none') };
  for (const name of Object.keys(env)) if (/^GIT_(DIR|WORK_TREE|INDEX_FILE|PREFIX)$/.test(name)) delete env[name];
  const work = path.join(root, 'work');
  const git = (...args) => execFileSync('git', args, { cwd: work, env, encoding: 'utf8', stdio: 'pipe' });
  await mkdir(path.join(work, 'docs/issues'), { recursive: true });
  await mkdir(path.join(work, 'tools'));
  for (const file of ['tools/journeys.mjs', 'tools/install-hooks.mjs', '.githooks']) {
    await cp(path.join(repo, file), path.join(work, file), { recursive: true });
  }
  await writeFile(path.join(work, 'docs/journeys.md'), start);
  git('init', '-q', '-b', 'main');
  git('config', 'user.name', 'Test');
  git('config', 'user.email', 'test@example.com');
  execFileSync(process.execPath, ['tools/install-hooks.mjs'], { cwd: work, env });
  git('add', '-A');
  git('commit', '-qm', 'start');
  return {
    work, git, env,
    write: (name, text) => writeFile(path.join(work, name), text),
    read: (name) => readFile(path.join(work, name), 'utf8'),
    close: () => rm(root, { recursive: true, force: true }),
  };
}

test('committing a completed issue updates and stages the table', async () => {
  const s = await scratch();
  try {
    assert.equal(s.git('config', 'core.hooksPath').trim(), '.githooks');
    await s.write('docs/issues/001-a.md', issue({ effort: '2' }));
    s.git('add', '-A');
    s.git('commit', '-qm', 'open');
    assert.match(await s.read('docs/journeys.md'), /\| 2 d \| 0% \|/);
    await s.write('docs/issues/001-a.md', issue({ effort: '2', status: 'Completed' }));
    s.git('commit', '-qam', 'done');
    assert.match(s.git('show', 'HEAD:docs/journeys.md'), /\| 2 d \| 100% \|/);
    assert.equal(s.git('status', '--porcelain'), '');
  } finally {
    await s.close();
  }
});

test('the hook counts only what is committed and keeps unstaged edits', async () => {
  const s = await scratch();
  try {
    await s.write('docs/issues/001-a.md', issue({ effort: '3', status: 'Completed' }));
    s.git('add', '-A');
    await s.write('docs/issues/002-b.md', issue({ effort: '1' }));
    await s.write('docs/journeys.md', start.replace('Send a message.', 'Send one message.'));
    s.git('commit', '-qm', 'one');
    assert.match(s.git('show', 'HEAD:docs/journeys.md'), /\| Send a message\. \| 3 d \| 100% \|/);
    assert.match(await s.read('docs/journeys.md'), /\| Send one message\. \| 3 d \| 100% \|/);
  } finally {
    await s.close();
  }
});

test('a merge commit and an applied patch update the table too', async () => {
  const s = await scratch();
  try {
    s.git('switch', '-qc', 'side');
    await s.write('docs/issues/001-a.md', issue({ effort: '2', status: 'Completed' }));
    s.git('add', '-A');
    s.git('commit', '-qm', 'side', '--no-verify');
    const patch = s.git('format-patch', '-1', '--stdout');
    s.git('switch', '-q', 'main');
    s.git('merge', '-q', '--no-ff', '--no-edit', 'side');
    assert.match(s.git('show', 'HEAD:docs/journeys.md'), /\| 2 d \| 100% \|/);
    assert.equal(s.git('rev-list', '--parents', '-n', '1', 'HEAD').trim().split(' ').length, 3, 'still a merge');
    assert.equal(s.git('status', '--porcelain'), '');
    s.git('reset', '-q', '--hard', 'HEAD~1');
    await s.write('../change.patch', patch);
    s.git('am', '-q', '../change.patch');
    assert.equal(s.git('log', '-1', '--format=%an %s').trim(), 'Test side');
    assert.match(s.git('show', 'HEAD:docs/journeys.md'), /\| 2 d \| 100% \|/);
    assert.equal(s.git('status', '--porcelain'), '');
  } finally {
    await s.close();
  }
});

test('a fast-forward rewrites no commit', async () => {
  const s = await scratch();
  try {
    s.git('switch', '-qc', 'side');
    await s.write('docs/issues/001-a.md', issue({ effort: '2', status: 'Completed' }));
    s.git('add', '-A');
    s.git('commit', '-qm', 'side', '--no-verify');
    const head = s.git('rev-parse', 'HEAD');
    s.git('switch', '-q', 'main');
    s.git('merge', '-q', 'side');
    assert.equal(s.git('rev-parse', 'HEAD'), head);
    assert.equal(s.git('status', '--porcelain'), '');
  } finally {
    await s.close();
  }
});

test('an unknown journey stops the commit', async () => {
  const s = await scratch();
  try {
    await s.write('docs/issues/001-a.md', issue({ journey: 'Fly away' }));
    s.git('add', '-A');
    assert.throws(() => s.git('commit', '-qm', 'bad'), /unknown journey/);
  } finally {
    await s.close();
  }
});

test('installing hooks outside a Git checkout does nothing', async () => {
  const root = await mkdtemp(path.join(tmpdir(), 'tutti-bot-nogit-'));
  try {
    await cp(path.join(repo, 'tools/install-hooks.mjs'), path.join(root, 'tools/install-hooks.mjs'));
    execFileSync(process.execPath, ['tools/install-hooks.mjs'], { cwd: root });
  } finally {
    await rm(root, { recursive: true, force: true });
  }
});
