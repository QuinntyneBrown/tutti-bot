// Traces to: L2-071 (a fake mail server, so that no test sends real email)
import assert from 'node:assert/strict';
import { connect as plain } from 'node:net';
import { test } from 'node:test';
import { connect as secure } from 'node:tls';
import { startFakeSmtp } from './fake-smtp.mjs';

/** Reads one SMTP reply and sends the next line. */
function conversation(socket) {
  let buffer = '';
  const waiting = [];
  const deliver = () => {
    const reply = /^(?:\d{3}-.*\r\n)*\d{3} .*\r\n/.exec(buffer)?.[0];
    if (!reply || !waiting.length) return;
    buffer = buffer.slice(reply.length);
    waiting.shift()(reply.trim());
  };
  socket.on('data', (chunk) => {
    buffer += chunk;
    deliver();
  });
  return {
    reply: () => new Promise((resolve) => (waiting.push(resolve), deliver())),
    say(line) {
      socket.write(`${line}\r\n`);
      return this.reply();
    },
  };
}

async function server(t, options) {
  const smtp = await startFakeSmtp(options);
  t.after(() => smtp.close());
  return smtp;
}

async function open(t, smtp) {
  const socket = secure({ host: '127.0.0.1', port: smtp.port, ca: smtp.certificate, servername: 'localhost' });
  t.after(() => socket.destroy());
  const talk = conversation(socket);
  assert.match(await talk.reply(), /^220 /);
  return talk;
}

async function send(talk, body) {
  assert.match(await talk.say('EHLO test'), /AUTH PLAIN LOGIN/);
  assert.match(await talk.say(`AUTH PLAIN ${Buffer.from('\0owner\0secret').toString('base64')}`), /^235/);
  assert.match(await talk.say('MAIL FROM:<bot@example.com>'), /^250/);
  assert.match(await talk.say('RCPT TO:<ana@example.com>'), /^250/);
  assert.match(await talk.say('DATA'), /^354/);
  assert.match(await talk.say(`${body}\r\n.`), /^250/);
}

test('records what is sent over TLS with a certificate made for the run', async (t) => {
  const smtp = await server(t);

  await send(await open(t, smtp), 'Subject: Hello\r\n\r\n..a line that began with a dot');

  assert.deepEqual(smtp.messages, [
    { from: 'bot@example.com', to: ['ana@example.com'], user: 'owner', data: 'Subject: Hello\r\n\r\n.a line that began with a dot' },
  ]);
});

test('upgrades a plain connection with STARTTLS', async (t) => {
  const smtp = await server(t, { security: 'starttls' });
  const socket = plain({ host: '127.0.0.1', port: smtp.port });
  t.after(() => socket.destroy());
  const talk = conversation(socket);
  await talk.reply();
  assert.match(await talk.say('EHLO test'), /STARTTLS/);
  assert.match(await talk.say('MAIL FROM:<bot@example.com>'), /^530/);
  assert.match(await talk.say('STARTTLS'), /^220/);
  socket.removeAllListeners('data');

  const upgraded = secure({ socket, ca: smtp.certificate, servername: 'localhost' });
  t.after(() => upgraded.destroy());
  await new Promise((resolve) => upgraded.once('secureConnect', resolve));
  await send(conversation(upgraded), 'x');

  assert.equal(smtp.messages.length, 1);
});

test('can offer no TLS at all', async (t) => {
  const smtp = await server(t, { security: 'none' });
  const socket = plain({ host: '127.0.0.1', port: smtp.port });
  t.after(() => socket.destroy());
  const talk = conversation(socket);
  await talk.reply();

  assert.doesNotMatch(await talk.say('EHLO test'), /STARTTLS|AUTH/);
});

test('can stall before answering', async (t) => {
  const smtp = await server(t, { security: 'none', stall: true });
  const socket = plain({ host: '127.0.0.1', port: smtp.port });
  t.after(() => socket.destroy());
  let heard = false;
  socket.on('data', () => (heard = true));

  await new Promise((resolve) => setTimeout(resolve, 100));

  assert.equal(heard, false);
});
