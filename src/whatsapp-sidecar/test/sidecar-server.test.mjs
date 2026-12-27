// Traces to: L2-046
import assert from 'node:assert/strict';
import { request } from 'node:http';
import { test } from 'node:test';
import { FakeTransport } from '../dist/fake-transport.js';
import { SidecarServer } from '../dist/sidecar-server.js';

const SECRET = 'synthetic-secret';
const SEND = { deliveryId: 'd1', messageId: 'M1', to: '+15550100001', text: 'Hello' };

async function start(t, options = {}) {
  const transport = new FakeTransport();
  await transport.start(() => {});
  const server = new SidecarServer({ secret: SECRET, transport, ...options });
  const port = await server.listen();
  t.after(() => server.close());
  const call = (method, path, { secret = SECRET, body, host } = {}) =>
    new Promise((resolve, reject) => {
      const headers = { ...(secret && { authorization: `Bearer ${secret}` }), ...(host && { host }) };
      const outgoing = request({ host: '127.0.0.1', port, method, path, headers }, (response) => {
        let text = '';
        response.on('data', (chunk) => (text += chunk));
        response.on('end', () => resolve({ status: response.statusCode, body: text && JSON.parse(text) }));
      });
      outgoing.on('error', reject);
      outgoing.end(body === undefined ? undefined : typeof body === 'string' ? body : JSON.stringify(body));
    });
  return { transport, call };
}

test('refuses a missing or wrong secret and another Host header', async (t) => {
  const { call, transport } = await start(t);

  assert.equal((await call('GET', '/status', { secret: null })).status, 401);
  assert.equal((await call('GET', '/status', { secret: 'wrong' })).status, 401);
  assert.equal((await call('POST', '/send', { secret: 'wrong', body: SEND })).status, 401);
  assert.equal((await call('GET', '/status', { host: 'evil.example.com' })).status, 403);
  assert.deepEqual(transport.sent, []);
});

test('refuses a peer that is not on the loopback interface', async (t) => {
  const { call } = await start(t, { peerAddress: () => '192.0.2.7' });

  assert.equal((await call('GET', '/status')).status, 403);
});

test('reports the state and pairs and unpairs', async (t) => {
  const { call } = await start(t);

  assert.equal((await call('GET', '/status')).body.state, 'disconnected');
  assert.equal((await call('POST', '/pair')).status, 202);
  assert.equal((await call('GET', '/status')).body.state, 'pairing');
  assert.equal((await call('POST', '/unpair')).status, 202);
  assert.equal((await call('GET', '/status')).body.state, 'loggedOut');
});

test('sends a delivery once, however often the host asks', async (t) => {
  const { call, transport } = await start(t);
  transport.connect();

  const answers = await Promise.all([1, 2, 3].map(() => call('POST', '/send', { body: SEND })));

  assert.deepEqual(answers.map((answer) => answer.status), [200, 200, 200]);
  assert.deepEqual(transport.sent, [SEND]);
});

test('lets a failed send be tried again', async (t) => {
  const { call, transport } = await start(t);

  assert.equal((await call('POST', '/send', { body: SEND })).status, 409);
  transport.connect();

  assert.equal((await call('POST', '/send', { body: SEND })).status, 200);
  assert.equal(transport.sent.length, 1);
});

test('refuses a body that is too large or not a send', async (t) => {
  const { call } = await start(t);

  assert.equal((await call('POST', '/send', { body: 'x'.repeat(256 * 1024 + 1) })).status, 413);
  assert.equal((await call('POST', '/send', { body: 'not json' })).status, 400);
  assert.equal((await call('POST', '/send', { body: { to: '+1' } })).status, 400);
  assert.equal((await call('GET', '/elsewhere')).status, 404);
});
