import assert from 'node:assert/strict';
import { mkdirSync, mkdtempSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { afterEach, beforeEach, test } from 'node:test';
import { MANIFEST, NOTES, check, hash } from './design-system-source.mjs';

const tokens = 'docs/design-system/tokens/tokens.css';
const component = 'src/tutti-bot-web/projects/components/src/lib/button/button.scss';
const commit = 'a'.repeat(40);
let root;

function write(path, content) {
  mkdirSync(dirname(join(root, path)), { recursive: true });
  writeFileSync(join(root, path), content);
}

function notes(...rows) {
  write(NOTES, `Commit ${commit}\n\n## Differences\n\n${rows.join('\n')}\n\n## Update\n`);
}

const row = (path, content, reason = 'Needed.') =>
  `| \`${path}\` | \`${content === null ? 'removed' : hash(Buffer.from(content)).slice(0, 12)}\` | ${reason} |`;

beforeEach(() => {
  root = mkdtempSync(join(tmpdir(), 'design-system-source-'));
  write(tokens, ':root {\n  --a: 1;\n}\n');
  write(component, '.button {}\n');
  const files = {
    [tokens]: hash(Buffer.from(':root {\n  --a: 1;\n}\n')),
    [component]: hash(Buffer.from('.button {}\n')),
  };
  write(MANIFEST, JSON.stringify({ commit, files }));
  notes();
});

afterEach(() => rmSync(root, { recursive: true, force: true }));

test('passes for an exact copy, whatever the line endings', () => {
  write(tokens, ':root {\r\n  --a: 1;\r\n}\r\n');
  assert.deepEqual(check(root), []);
});

test('fails when a token changes without a note', () => {
  write(tokens, ':root {\n  --a: 2;\n}\n');
  assert.match(check(root).join(), /tokens\.css was changed without a note/);
});

test('fails when a shared component is added or removed without a note', () => {
  rmSync(join(root, component));
  write('src/tutti-bot-web/projects/components/src/lib/extra/extra.ts', 'export {};\n');
  const problems = check(root).join('\n');
  assert.match(problems, /button\.scss was removed without a note/);
  assert.match(problems, /extra\.ts was added without a note/);
});

test('accepts a noted change, then fails when the file changes again', () => {
  write(component, '.button { gap: 0 }\n');
  notes(row(component, '.button { gap: 0 }\n'));
  assert.deepEqual(check(root), []);

  write(component, '.button { gap: 1px }\n');
  assert.match(check(root).join(), /changed after its note/);
});

test('accepts a noted removal', () => {
  rmSync(join(root, component));
  notes(row(component, null));
  assert.deepEqual(check(root), []);
});

test('rejects a note without a reason and a note with no difference', () => {
  write(component, '.button { gap: 0 }\n');
  notes(row(component, '.button { gap: 0 }\n', ''), row(tokens, 'anything'));
  const problems = check(root).join('\n');
  assert.match(problems, /button\.scss was changed without a note/);
  assert.match(problems, /tokens\.css, which does not differ/);
});

test('fails when the notes name another source commit', () => {
  write(NOTES, 'Commit unknown\n\n## Differences\n');
  assert.match(check(root).join(), /does not name the source commit/);
});
