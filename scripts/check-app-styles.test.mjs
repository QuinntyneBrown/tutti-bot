// Traces to: L2-043 (no second palette, type scale or component style)
import assert from 'node:assert/strict';
import { mkdtempSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { test } from 'node:test';
import { findViolations } from './check-app-styles.mjs';

function folder(t, files) {
  const path = mkdtempSync(join(tmpdir(), 'tutti-bot-styles-'));
  t.after(() => rmSync(path, { recursive: true, force: true }));
  for (const [name, text] of Object.entries(files)) writeFileSync(join(path, name), text);
  return path;
}

test('layout rules pass', (t) => {
  const path = folder(t, {
    'page.scss': '.page { display: grid; gap: var(--space-4); border-radius: var(--radius-md); }',
    'page.html': '<div class="page__row"></div>',
  });

  assert.deepEqual(findViolations(path), []);
});

test('colour, font and type size fail, by token too', (t) => {
  const path = folder(t, {
    'page.scss': [
      '.a { color: #fff; }',
      '.b { background-color: var(--color-bg-canvas); }',
      '.c {\n  font-size: 14px;\n}',
      '.d { border: 1px solid red; }',
    ].join('\n'),
    'page.html': '<p style="color: red">x</p>',
  });

  assert.equal(findViolations(path).length, 5);
});

test('the application declares none', () => {
  assert.deepEqual(findViolations(), []);
});
