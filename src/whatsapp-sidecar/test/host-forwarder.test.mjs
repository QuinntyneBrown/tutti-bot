// Traces to: L2-046
import assert from 'node:assert/strict';
import { test } from 'node:test';
import { HostForwarder } from '../dist/host-forwarder.js';
import { fakeHost, until } from './support.mjs';

const message = (id, text) => ({
  type: 'message', id, from: '+15550100001', chat: '+15550100001', fromMe: false, group: false, text, at: '2026-05-01T09:00:00Z',
});

function forwarder(t, url, firstDelayMs = 5) {
  const made = new HostForwarder({ hostUrl: url, secret: 's', firstDelayMs });
  t.after(() => made.close());
  return made;
}

test('passes a message on unchanged, with the secret', async (t) => {
  const host = await fakeHost(t);

  forwarder(t, host.url).forward(message('1', '  spaced\n\n  emoji 🎯  '));
  await until(() => host.events.length === 1);

  assert.equal(host.events[0].path, '/sidecar/events');
  assert.equal(host.events[0].authorization, 'Bearer s');
  assert.deepEqual(host.events[0].body, message('1', '  spaced\n\n  emoji 🎯  '));
});

test('retries until the host accepts, keeping messages in order', async (t) => {
  const host = await fakeHost(t, [503, 500, 202]);
  const forward = forwarder(t, host.url);

  forward.forward(message('1', 'first'));
  forward.forward(message('2', 'second'));
  await until(() => host.events.length === 4);

  assert.deepEqual(host.events.map((event) => event.body.id), ['1', '1', '1', '2']);
});

test('keeps states and pairing codes in order', async (t) => {
  const host = await fakeHost(t, [503, 202]);
  const forward = forwarder(t, host.url);

  forward.forward({ type: 'status', state: 'pairing', at: '2026-05-01T09:00:00Z' });
  forward.forward({ type: 'qr', code: 'synthetic', expiresAt: '2026-05-01T09:01:00Z' });
  await until(() => host.events.length === 3);

  assert.deepEqual(host.events.map((event) => event.body.type), ['status', 'status', 'qr']);
});

test('does not let a waiting message hold back the state, and drops a state that is out of date', async (t) => {
  const host = await fakeHost(t, [503, 202]);
  const forward = forwarder(t, host.url, 1000);

  forward.forward({ type: 'status', state: 'pairing', at: '2026-05-01T09:00:00Z' });
  await until(() => host.events.length === 1);
  forward.forward({ type: 'status', state: 'connected', at: '2026-05-01T09:00:01Z' });
  await until(() => host.events.some((event) => event.body.state === 'connected'));
  await new Promise((resolve) => setTimeout(resolve, 60));

  assert.equal(host.events.filter((event) => event.body.state === 'pairing').length, 1);
});
