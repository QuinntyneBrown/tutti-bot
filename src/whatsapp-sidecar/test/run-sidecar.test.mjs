// Traces to: L2-046
import assert from 'node:assert/strict';
import { spawn } from 'node:child_process';
import { randomBytes } from 'node:crypto';
import { readFile } from 'node:fs/promises';
import { createInterface } from 'node:readline';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';
import { temporaryFolder } from './support.mjs';

const ENTRY = fileURLToPath(new URL('../dist/sidecar.js', import.meta.url));

function run(t) {
  const child = spawn(process.execPath, [ENTRY], { stdio: ['pipe', 'pipe', 'pipe'] });
  t.after(() => child.kill('SIGKILL'));
  const exited = new Promise((resolve) => child.once('exit', resolve));
  const lines = createInterface({ input: child.stdout });
  return { child, exited, line: new Promise((resolve) => lines.once('line', resolve)) };
}

test('takes its secret on standard input, says where it listens and exits when the input closes', async (t) => {
  const { child, exited, line } = run(t);
  const start = {
    protocol: 1,
    secret: 'synthetic-secret',
    stateKey: randomBytes(32).toString('base64'),
    hostUrl: 'http://127.0.0.1:1',
    stateDir: await temporaryFolder(t),
  };

  child.stdin.write(`${JSON.stringify(start)}\n`);
  const ready = JSON.parse(await line);
  const response = await fetch(`http://127.0.0.1:${ready.port}/status`, {
    headers: { authorization: 'Bearer synthetic-secret' },
  });
  assert.equal(ready.ready, true);
  assert.equal((await response.json()).state, 'disconnected');
  child.stdin.end();

  assert.equal(await exited, 0);
});

test('exits with a failure on a start line it does not understand', async (t) => {
  const { child, exited } = run(t);

  child.stdin.end('{"protocol":2}\n');

  assert.equal(await exited, 1);
});

test('depends on Baileys alone: no database, and nothing that decides', async () => {
  const manifest = JSON.parse(await readFile(new URL('../package.json', import.meta.url)));

  assert.deepEqual(Object.keys(manifest.dependencies), ['baileys']);
});
