import assert from 'node:assert/strict';
import { randomBytes } from 'node:crypto';
import { EventEmitter } from 'node:events';
import { readFile, readdir } from 'node:fs/promises';
import { request } from 'node:http';
import { join } from 'node:path';
import { test } from 'node:test';
import ts from 'typescript';
import { baileysAuth } from '../dist/baileys-auth.js';
import { EncryptedAuthState } from '../dist/encrypted-auth-state.js';
import { FakeTransport } from '../dist/fake-transport.js';
import { SidecarServer } from '../dist/sidecar-server.js';
import { WhatsAppSocket } from '../dist/whats-app-socket.js';
import { temporaryFolder } from './support.mjs';

const SECRET = 'synthetic-secret';
const SEND = { deliveryId: 'd1', messageId: 'M1', to: '+15550100001', text: 'Hello' };
const CALLS = [['GET', '/status'], ['POST', '/pair'], ['POST', '/unpair'], ['POST', '/send', SEND]];

async function serve(t, peerAddress) {
  const transport = new FakeTransport();
  await transport.start(() => {});
  transport.connect();
  const server = new SidecarServer({ secret: SECRET, transport, peerAddress });
  const port = await server.listen();
  t.after(() => server.close());
  const call = ([method, path, body], secret = SECRET) =>
    new Promise((resolve, reject) => {
      const headers = secret ? { authorization: `Bearer ${secret}` } : {};
      const outgoing = request({ host: '127.0.0.1', port, method, path, headers }, (response) => {
        response.resume();
        response.on('end', () => resolve(response.statusCode));
      });
      outgoing.on('error', reject);
      outgoing.end(body && JSON.stringify(body));
    });
  return { transport, call };
}

// Traces to: L2-046
test('a request without the secret or from another address is refused', async (t) => {
  const local = await serve(t);
  const remote = await serve(t, () => '192.0.2.7');

  for (const attempt of CALLS) {
    assert.equal(await local.call(attempt, null), 401, `no secret: ${attempt[1]}`);
    assert.equal(await local.call(attempt, 'wrong'), 401, `wrong secret: ${attempt[1]}`);
    assert.equal(await remote.call(attempt), 403, `another address: ${attempt[1]}`);
  }

  for (const { transport } of [local, remote]) {
    assert.equal(transport.status().state, 'connected');
    assert.deepEqual(transport.sent, []);
  }
});

// Traces to: L2-046
test('a signed request from the loopback interface is answered', async (t) => {
  const { call, transport } = await serve(t);

  assert.equal(await call(CALLS[0]), 200);
  assert.equal(await call(CALLS[3]), 200);
  assert.deepEqual(transport.sent, [SEND]);
});

/** What in the sources reaches beyond passing messages: an import of anything else, or a word for deciding. */
function beyondTransport(sources) {
  const found = [];
  for (const [file, code] of Object.entries(sources)) {
    for (const { fileName } of ts.preProcessFile(code, true, true).importedFiles) {
      const own = fileName.startsWith('./') && `${fileName.slice(2, -3)}.ts` in sources;
      if (!own && !/^(node:|baileys($|\/))/.test(fileName)) found.push(`${file}: imports ${fileName}`);
    }
    if (/\b(import|require)\s*\(\s*[^'"\s)]/.test(code)) found.push(`${file}: imports a computed name`);
    const words = `${file}\n${code}`.replace(/\/\*[\s\S]*?\*\/|(?<=^|\s)\/\/.*$/gm, '');
    const word = words.match(/approv|polic|rout(e|ing)|owner/i);
    if (word) found.push(`${file}: says ${word[0]}`);
  }
  return found;
}

async function sidecarSources() {
  const folder = new URL('../src/', import.meta.url);
  const files = await readdir(folder, { recursive: true });
  const read = async (file) => [file, await readFile(new URL(file, folder), 'utf8')];
  return Object.fromEntries(await Promise.all(files.filter((file) => file.endsWith('.ts')).map(read)));
}

// Traces to: L2-046
test('the sidecar holds no approval, routing or policy logic', async () => {
  const sources = await sidecarSources();

  assert.ok('sidecar.ts' in sources);
  assert.deepEqual(beyondTransport(sources), []);
});

// Traces to: L2-046
test('a planted routing import is reported', async () => {
  const sources = await sidecarSources();
  const plant = (line) => beyondTransport({ ...sources, 'sidecar.ts': `${line}\n${sources['sidecar.ts']}` });

  assert.deepEqual(plant("import { pick } from '../../host/bot-router.js';"), [
    'sidecar.ts: imports ../../host/bot-router.js',
    'sidecar.ts: says route',
  ]);
  assert.deepEqual(plant("const pick = await import('message-router');"), [
    'sidecar.ts: imports message-router',
    'sidecar.ts: says route',
  ]);
  assert.deepEqual(plant('const pick = await import(name);'), ['sidecar.ts: imports a computed name']);
  assert.deepEqual(plant('const approve = () => true;'), ['sidecar.ts: says approv']);
});

/** A sidecar run over the folder, with a socket that connects to nothing. */
async function run(t, folder, key) {
  const sockets = [];
  const transport = new WhatsAppSocket(new EncryptedAuthState(folder, key), {
    connect: (auth) => {
      const socket = { auth, ev: new EventEmitter(), end: () => {} };
      sockets.push(socket);
      return socket;
    },
  });
  t.after(() => transport.stop());
  await transport.start(() => {});
  return { transport, sockets };
}

async function pairedFolder(t, key) {
  // Removed by the test's own cleanup, after the runs that write to it have stopped.
  const folder = await temporaryFolder(t);
  const first = await run(t, folder, key);
  await first.transport.pair();
  const [{ auth, ev }] = first.sockets;
  auth.creds.me = { id: '15550100001@s.whatsapp.net', name: 'synthetic-owner' };
  ev.emit('creds.update', {});
  await auth.keys.set({ session: { '15550100001.0': Buffer.from('synthetic-signal-session') } });
  await first.transport.stop();
  return folder;
}

// Traces to: L2-050
test('the saved sign-in state cannot be used without the key', async (t) => {
  const folder = await pairedFolder(t, randomBytes(32));

  const names = await readdir(folder);
  assert.equal(names.length, 2);
  for (const name of names) {
    const stored = (await readFile(join(folder, name))).toString('latin1');
    assert.doesNotMatch(`${name} ${stored}`, /synthetic|15550100001|noiseKey/);
  }
  await assert.rejects(run(t, folder, randomBytes(32)), /authenticate/);
  await assert.rejects(run(t, folder, Buffer.alloc(0)), /32 bytes/);
});

// Traces to: L2-050
test('a restart with the key reads the sign-in state again', async (t) => {
  const key = randomBytes(32);
  const folder = await pairedFolder(t, key);
  await assert.rejects(run(t, folder, randomBytes(32)), /authenticate/);

  const again = await run(t, folder, key);

  assert.equal(again.sockets.length, 1);
  const { creds, keys } = again.sockets[0].auth;
  assert.equal(creds.me.name, 'synthetic-owner');
  const { '15550100001.0': session } = await keys.get('session', ['15550100001.0']);
  assert.equal(String(session), 'synthetic-signal-session');
  assert.deepEqual((await baileysAuth(new EncryptedAuthState(folder, key))).state.creds.noiseKey, creds.noiseKey);
});
