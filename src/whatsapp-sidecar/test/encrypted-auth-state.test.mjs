// Traces to: L2-046 (the sign-in state is encrypted at rest)
import assert from 'node:assert/strict';
import { randomBytes } from 'node:crypto';
import { readFile, readdir } from 'node:fs/promises';
import { join } from 'node:path';
import { test } from 'node:test';
import { EncryptedAuthState } from '../dist/encrypted-auth-state.js';
import { temporaryFolder } from './support.mjs';

test('writes what only the same key reads back, under names that say nothing', async (t) => {
  const folder = await temporaryFolder(t);
  const key = randomBytes(32);
  const state = new EncryptedAuthState(folder, key);

  await state.write('session-15550100001', Buffer.from('synthetic signal key'));

  const [name] = await readdir(folder);
  assert.doesNotMatch(name, /session|1555/);
  assert.doesNotMatch((await readFile(join(folder, name))).toString('latin1'), /synthetic/);
  assert.equal(String(await state.read('session-15550100001')), 'synthetic signal key');
  await assert.rejects(new EncryptedAuthState(folder, randomBytes(32)).read('session-15550100001'));
});

test('answers nothing for what was removed or cleared', async (t) => {
  const state = new EncryptedAuthState(await temporaryFolder(t), randomBytes(32));
  await state.write('a', Buffer.from('1'));
  await state.write('b', Buffer.from('2'));

  await state.remove('a');
  assert.equal(await state.read('a'), null);
  await state.clear();

  assert.equal(await state.read('b'), null);
});

test('refuses a key of the wrong length', () => {
  assert.throws(() => new EncryptedAuthState('unused', randomBytes(16)), /32 bytes/);
});
