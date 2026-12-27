// Guards the design system copied from Tutti. See docs/design-system/SOURCE.md.
//
//   node scripts/design-system-source.mjs                        check for drift without a note
//   node scripts/design-system-source.mjs record <tutti> [ref]   record a new copy in the manifest
//   node scripts/design-system-source.mjs verify-source <tutti>  compare the manifest with Tutti
import { execFileSync } from 'node:child_process';
import { createHash } from 'node:crypto';
import { existsSync, readFileSync, readdirSync, writeFileSync } from 'node:fs';
import { join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

export const MANIFEST = 'docs/design-system/source-manifest.json';
export const NOTES = 'docs/design-system/SOURCE.md';
/** Folders copied whole from Tutti. */
export const ROOTS = [
  { local: 'docs/design-system', source: 'docs/design-system' },
  {
    local: 'src/tutti-bot-web/projects/components',
    source: 'frontend/projects/components',
  },
];
/** Single files copied from somewhere else in Tutti. */
export const FILES = [
  { local: 'docs/design-system/LICENSE', source: 'LICENSE' },
  { local: 'src/tutti-bot-web/projects/components/LICENSE', source: 'LICENSE' },
];
const OWN = new Set([MANIFEST, NOTES]);
const IGNORED = new Set(['.DS_Store', '.cache', 'node_modules']);
const REMOVED = 'removed';

/** SHA-256 of a file's content. Text is hashed with LF endings, so a Windows checkout matches. */
export function hash(content) {
  const text = content.includes(0)
    ? content
    : Buffer.from(content.toString('latin1').replace(/\r\n/g, '\n'), 'latin1');
  return createHash('sha256').update(text).digest('hex');
}

function walk(root, folder) {
  if (!existsSync(join(root, folder))) return [];
  return readdirSync(join(root, folder), { withFileTypes: true })
    .filter((entry) => !IGNORED.has(entry.name))
    .flatMap((entry) => {
      const path = `${folder}/${entry.name}`;
      return entry.isDirectory() ? walk(root, path) : [path];
    });
}

/** The rows of the Differences table: path, recorded hash (or "removed") and reason. */
export function readNotes(markdown) {
  const section = markdown.split(/^## Differences$/m)[1]?.split(/^## /m)[0] ?? '';
  const rows = new Map();
  for (const line of section.split('\n')) {
    const match = /^\|\s*`([^`]+)`\s*\|\s*`([^`]+)`\s*\|(.*)\|\s*$/.exec(line.trimEnd());
    if (match) rows.set(match[1], { recorded: match[2], reason: match[3].trim() });
  }
  return rows;
}

/** Every difference between the working tree and the recorded copy that lacks a current note. */
export function check(root) {
  const manifest = JSON.parse(readFileSync(join(root, MANIFEST), 'utf8'));
  const markdown = readFileSync(join(root, NOTES), 'utf8');
  const notes = readNotes(markdown);
  const problems = [];
  if (!markdown.includes(manifest.commit)) {
    problems.push(`${NOTES} does not name the source commit ${manifest.commit}.`);
  }

  const present = new Set([
    ...ROOTS.flatMap(({ local }) => walk(root, local)),
    ...FILES.map(({ local }) => local).filter((path) => existsSync(join(root, path))),
  ]);
  const paths = new Set([...Object.keys(manifest.files), ...present]);
  const differences = new Map();
  for (const path of paths) {
    if (OWN.has(path)) continue;
    const current = present.has(path) ? hash(readFileSync(join(root, path))) : REMOVED;
    const source = manifest.files[path];
    if (current === source) continue;
    const kind = source === undefined ? 'added' : current === REMOVED ? REMOVED : 'changed';
    differences.set(path, { kind, current: current === REMOVED ? REMOVED : current.slice(0, 12) });
  }

  for (const [path, { kind, current }] of differences) {
    const note = notes.get(path);
    if (!note?.reason) {
      problems.push(`${path} was ${kind} without a note. Add to ${NOTES}: \`${current}\``);
    } else if (note.recorded !== current) {
      problems.push(`${path} changed after its note. Review the note, then record \`${current}\`.`);
    }
  }
  for (const path of notes.keys()) {
    if (!differences.has(path)) {
      problems.push(`${NOTES} notes ${path}, which does not differ from the recorded copy.`);
    }
  }
  return problems.sort();
}

function git(repository, args) {
  return execFileSync('git', ['-C', repository, ...args], { maxBuffer: 64 * 1024 * 1024 });
}

/** The manifest that a copy of `ref` should produce. Reads Git objects, never the working tree. */
export function manifestFrom(repository, ref) {
  const commit = git(repository, ['rev-parse', '--verify', `${ref}^{commit}`]).toString().trim();
  const read = (path) => hash(git(repository, ['cat-file', 'blob', `${commit}:${path}`]));
  const files = {};
  for (const { local, source } of ROOTS) {
    const listing = git(repository, ['ls-tree', '-r', '-z', '--name-only', commit, '--', source]);
    for (const path of listing.toString().split('\0').filter(Boolean)) {
      files[local + path.slice(source.length)] = read(path);
    }
  }
  for (const { local, source } of FILES) files[local] = read(source);
  return {
    repository: 'https://github.com/QuinntyneBrown/tutti',
    commit,
    files: Object.fromEntries(Object.entries(files).sort(([a], [b]) => (a < b ? -1 : 1))),
  };
}

function main([command = 'check', repository, ref]) {
  const root = resolve(fileURLToPath(new URL('..', import.meta.url)));
  if (command === 'check') {
    const problems = check(root);
    for (const problem of problems) console.error(problem);
    if (problems.length) process.exit(1);
    console.log('The design system matches its recorded copy, apart from the noted differences.');
  } else if (command === 'record' && repository) {
    const manifest = manifestFrom(repository, ref ?? 'origin/main');
    writeFileSync(join(root, MANIFEST), `${JSON.stringify(manifest, null, 2)}\n`);
    console.log(`Recorded ${Object.keys(manifest.files).length} files from ${manifest.commit}.`);
  } else if (command === 'verify-source' && repository) {
    const recorded = JSON.parse(readFileSync(join(root, MANIFEST), 'utf8'));
    const actual = manifestFrom(repository, recorded.commit);
    if (JSON.stringify(recorded) !== JSON.stringify(actual)) {
      console.error(`${MANIFEST} does not match Tutti commit ${recorded.commit}.`);
      process.exit(1);
    }
    console.log(`${MANIFEST} matches Tutti commit ${recorded.commit}.`);
  } else {
    console.error('Usage: design-system-source.mjs [check | record <tutti> [ref] | verify-source <tutti>]');
    process.exit(2);
  }
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  main(process.argv.slice(2));
}
