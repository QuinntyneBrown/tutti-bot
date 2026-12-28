// Traces to: L2-046 (Baileys behind the transport interface; no connection is made here)
import assert from 'node:assert/strict';
import { randomBytes } from 'node:crypto';
import { EventEmitter } from 'node:events';
import { test } from 'node:test';
import { EncryptedAuthState } from '../dist/encrypted-auth-state.js';
import { WhatsAppSocket } from '../dist/whats-app-socket.js';
import { temporaryFolder, until } from './support.mjs';

async function start(t) {
  const sockets = [];
  const connect = (auth) => {
    const socket = { auth, ev: new EventEmitter(), sent: [], ended: false };
    socket.sendMessage = async (...args) => socket.sent.push(args);
    socket.logout = async () => {};
    socket.end = () => (socket.ended = true);
    sockets.push(socket);
    return socket;
  };
  const events = [];
  let transport;
  // Registered before the folder, so that it has stopped writing when the folder is removed.
  t.after(() => transport.stop());
  transport = new WhatsAppSocket(new EncryptedAuthState(await temporaryFolder(t), randomBytes(32)), {
    connect,
    retryDelayMs: 5,
  });
  await transport.start((event) => events.push(event));
  return { transport, sockets, events };
}

test('does not connect before the owner has asked to pair', async (t) => {
  const { sockets, transport } = await start(t);

  assert.equal(sockets.length, 0);
  assert.equal(transport.status().state, 'disconnected');
});

test('shows the code, then connected, and saves the sign-in', async (t) => {
  const { transport, sockets, events } = await start(t);
  await transport.pair();

  sockets[0].ev.emit('connection.update', { qr: 'synthetic-code' });
  sockets[0].ev.emit('creds.update', {});
  sockets[0].ev.emit('connection.update', { connection: 'open' });

  assert.equal(events.find((event) => event.type === 'qr').code, 'synthetic-code');
  assert.deepEqual(events.filter((event) => event.type === 'status').map((event) => event.state), ['pairing', 'connected']);
});

test('stops when no code was scanned, and pairs again when asked', async (t) => {
  const { transport, sockets, events } = await start(t);
  await transport.pair();
  sockets[0].ev.emit('connection.update', { qr: 'synthetic-code' });

  sockets[0].ev.emit('connection.update', { connection: 'close', lastDisconnect: { error: { output: { statusCode: 408 } } } });
  await new Promise((resolve) => setTimeout(resolve, 40));
  assert.equal(sockets.length, 1);
  assert.equal(events.at(-1).state, 'disconnected');

  await transport.pair();
  assert.equal(sockets.length, 2);
  sockets[1].ev.emit('connection.update', { connection: 'close', lastDisconnect: { error: { output: { statusCode: 515 } } } });
  await until(() => sockets.length === 3);
});

test('reconnects after a lost connection and forgets the sign-in when logged out', async (t) => {
  const { transport, sockets, events } = await start(t);
  await transport.pair();
  sockets[0].ev.emit('connection.update', { connection: 'open' });

  sockets[0].ev.emit('connection.update', { connection: 'close', lastDisconnect: { error: { output: { statusCode: 428 } } } });
  await until(() => sockets.length === 2);
  sockets[1].ev.emit('connection.update', { connection: 'close', lastDisconnect: { error: { output: { statusCode: 401 } } } });
  await new Promise((resolve) => setTimeout(resolve, 40));

  assert.equal(sockets.length, 2);
  assert.equal(events.at(-1).state, 'loggedOut');
});

test('passes on text messages with numbers, and nothing else', async (t) => {
  const { transport, sockets, events } = await start(t);
  await transport.pair();

  sockets[0].ev.emit('messages.upsert', {
    type: 'notify',
    messages: [
      { key: { id: 'A', remoteJid: '15550100001@s.whatsapp.net' }, message: { conversation: ' hi ' }, messageTimestamp: 1_777_000_000 },
      { key: { id: 'B', remoteJid: '9999@lid', remoteJidAlt: '15550100002:3@s.whatsapp.net', fromMe: true }, message: { extendedTextMessage: { text: 'note' } }, messageTimestamp: 1_777_000_001 },
      { key: { id: 'C', remoteJid: '123-4@g.us', participant: '15550100003@s.whatsapp.net' }, message: { conversation: 'group' }, messageTimestamp: 1_777_000_002 },
      { key: { id: 'D', remoteJid: '15550100001@s.whatsapp.net' }, message: { imageMessage: {} }, messageTimestamp: 1_777_000_003 },
    ],
  });
  sockets[0].ev.emit('messages.upsert', {
    type: 'append',
    messages: [{ key: { id: 'E', remoteJid: '15550100001@s.whatsapp.net' }, message: { conversation: 'history' } }],
  });

  const messages = events.filter((event) => event.type === 'message');
  assert.deepEqual(messages.map((m) => [m.id, m.from, m.chat, m.fromMe, m.group, m.text]), [
    ['A', '+15550100001', '+15550100001', false, false, ' hi '],
    ['B', '+15550100002', '+15550100002', true, false, 'note'],
    ['C', '+15550100003', '123-4@g.us', false, true, 'group'],
  ]);
  assert.equal(messages[0].at, new Date(1_777_000_000_000).toISOString());
});

test('sends text under the identifier the host chose, only while connected', async (t) => {
  const { transport, sockets } = await start(t);
  const message = { deliveryId: 'd', messageId: 'M1', to: '+15550100001', text: 'Hello' };
  await assert.rejects(transport.send(message), /not connected/);
  await transport.pair();
  sockets[0].ev.emit('connection.update', { connection: 'open' });

  await transport.send(message);

  assert.deepEqual(sockets[0].sent, [['15550100001@s.whatsapp.net', { text: 'Hello' }, { messageId: 'M1' }]]);
});
