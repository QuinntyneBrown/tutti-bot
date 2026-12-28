// Contract tests: the double answers each documented request in the shape docs/client-api of Tutti gives.
import assert from 'node:assert/strict';
import { createHmac } from 'node:crypto';
import http from 'node:http';
import test from 'node:test';
import { startTuttiDouble } from './doubles/tutti-double.mjs';

const draft = (extra = {}) => ({ kind: 'custom', title: 'Synthetic job', prompt: 'Say hello.', ...extra });
const thinking = (extra = {}) =>
  draft({ output: { format: 'json', schema: { type: 'object', required: ['actions', 'more'] } }, ...extra });

async function using(options, body) {
  const tutti = await startTuttiDouble(options);
  const call = async (path, { method = 'GET', body: sent, headers = {} } = {}) => {
    const response = await fetch(tutti.url + path, {
      method,
      headers: { Authorization: `Bearer ${tutti.token}`, 'Content-Type': 'application/json', ...headers },
      body: sent === undefined ? undefined : JSON.stringify(sent),
    });
    const text = await response.text();
    return { status: response.status, headers: response.headers, text, body: text.startsWith('{') || text.startsWith('[') ? JSON.parse(text) : null };
  };
  const send = (job, headers) => call('/api/jobs', { method: 'POST', body: job, headers });
  try {
    await body({ tutti, call, send });
  } finally {
    await tutti.close();
  }
}

test('who the token signs in as, and 401 for any other token', () => using({}, async ({ tutti, call }) => {
  assert.deepEqual(Object.keys((await call('/api/client')).body), ['id', 'name']);
  const bad = await call('/api/client', { headers: { Authorization: 'Bearer wrong' } });
  assert.equal(bad.status, 401);
  assert.equal(tutti.requests.length, 2);
}));

test('an agent with scripted answers runs the job', () => using({}, async ({ tutti, call, send }) => {
  tutti.script([{ output: { actions: [], more: false } }, { status: 'Failed', summary: 'The output does not match the schema' }]);
  const first = (await send(thinking())).body;
  assert.deepEqual([first.status, first.deduplicated], ['Queued', false]);
  const done = (await call(`/api/jobs/${first.jobId}`)).body;
  assert.equal(done.status, 'Succeeded');
  assert.deepEqual(done.result.output, { actions: [], more: false });
  assert.equal(done.attemptCount, 1);
  const second = (await send(thinking())).body;
  const failed = (await call(`/api/jobs/${second.jobId}`)).body;
  assert.deepEqual([failed.status, failed.result.summary], ['Failed', 'The output does not match the schema']);
}));

test('without a script a thinking job replies to the owner', () => using({}, async ({ call, send }) => {
  const prompt = 'Bot\n## The owner\'s message\nHello there\n## Recent messages\nOwner: earlier';
  const { jobId } = (await send(thinking({ prompt }))).body;
  const { result } = (await call(`/api/jobs/${jobId}`)).body;
  assert.equal(result.output.actions[0].kind, 'message.owner');
  assert.match(result.output.actions[0].values.text, /Hello there/);
}));

test('a held job stays running until it is released', () => using({}, async ({ tutti, call, send }) => {
  tutti.hold();
  const { jobId } = (await send(draft())).body;
  assert.equal((await call(`/api/jobs/${jobId}`)).body.status, 'Running');
  tutti.release();
  assert.equal((await call(`/api/jobs/${jobId}`)).body.status, 'Succeeded');
}));

test('an idempotency key returns the first job for 24 hours', () => using({}, async ({ tutti, send }) => {
  const key = { 'Idempotency-Key': 'key-1' };
  const first = await send(draft(), key);
  const again = await send(draft(), key);
  assert.equal(again.body.jobId, first.body.jobId);
  assert.equal(again.body.deduplicated, true);
  assert.equal(again.headers.get('idempotency-replayed'), 'true');
  assert.equal((await send(draft({ prompt: 'Other' }), key)).status, 422);
  tutti.advance(24 * 3600 + 1);
  assert.notEqual((await send(draft(), key)).body.jobId, first.body.jobId);
}));

test('a lost reply leaves the job made, and the same key finds it', () => using({}, async ({ tutti, send }) => {
  tutti.fault({ kind: 'lose-reply' });
  await assert.rejects(send(draft(), { 'Idempotency-Key': 'k' }));
  assert.equal(tutti.jobs.size, 1);
  assert.equal((await send(draft(), { 'Idempotency-Key': 'k' })).body.deduplicated, true);
}));

test('statuses 401, 429 and 502 can be injected', () => using({}, async ({ tutti, call }) => {
  tutti.fault({ kind: 'status', status: 429 });
  tutti.fault({ kind: 'status', status: 502 });
  const limited = await call('/api/client');
  assert.deepEqual([limited.status, limited.headers.get('retry-after')], [429, '60']);
  assert.equal((await call('/api/client')).status, 502);
  assert.equal((await call('/api/client')).status, 200);
}));

test('drafts outside the documented limits are refused', () => using({}, async ({ send }) => {
  for (const bad of [
    draft({ extra: 1 }), draft({ kind: 'dance' }), draft({ title: 'x'.repeat(201) }), draft({ prompt: 'x'.repeat(65_537) }),
    draft({ timeLimitSeconds: 59 }), draft({ maxAttempts: 6 }), { kind: 'custom', title: 'No prompt' },
    draft({ callback: { url: 'http://example.com/x', secret: 'a'.repeat(32) } }),
  ]) {
    assert.equal((await send(bad)).status, 400, JSON.stringify(bad).slice(0, 80));
  }
}));

test('jobs are listed by status and title, newest first', () => using({}, async ({ tutti, call, send }) => {
  tutti.hold();
  await send(draft({ title: 'alpha one' }));
  await send(draft({ title: 'beta two' }));
  assert.deepEqual((await call('/api/jobs?status=active')).body.items.map((job) => job.title), ['beta two', 'alpha one']);
  assert.equal((await call('/api/jobs?q=alpha')).body.total, 1);
  assert.equal((await call('/api/jobs?status=done')).body.total, 0);
}));

test('cancel ends a job once', () => using({}, async ({ tutti, call, send }) => {
  tutti.hold();
  const { jobId } = (await send(draft())).body;
  const cancelled = await call(`/api/jobs/${jobId}/cancel`, { method: 'POST' });
  assert.equal(cancelled.status, 202);
  assert.equal((await call(`/api/jobs/${jobId}`)).body.status, 'Cancelled');
  assert.equal((await call(`/api/jobs/${jobId}/cancel`, { method: 'POST' })).status, 409);
}));

test('a waiting job says why', () => using({}, async ({ tutti, call, send }) => {
  tutti.wait({ reason: 'agent-signed-out', message: 'Claude is signed out.' });
  const sent = (await send(draft())).body;
  assert.equal(sent.waiting.reason, 'agent-signed-out');
  assert.equal((await call(`/api/jobs/${sent.jobId}`)).body.status, 'Queued');
}));

test('the event stream reports status and result, resumes and resets', () => using({}, async ({ call, send }) => {
  const { jobId } = (await send(draft())).body;
  const accept = { Accept: 'text/event-stream' };
  const stream = (await call(`/api/jobs/${jobId}/events`, { headers: accept })).text;
  assert.match(stream, /^retry: 2000\n\n/);
  assert.match(stream, /event: status\ndata: .*"status":"Running"/);
  assert.match(stream, /event: status\ndata: .*"status":"Succeeded".*"result"/);
  assert.match(stream, /event: end\ndata: \{\}/);
  const last = [...stream.matchAll(/^id: (.+)$/gm)].at(-2)[1];
  const resumed = (await call(`/api/jobs/${jobId}/events`, { headers: { ...accept, 'Last-Event-ID': last } })).text;
  assert.doesNotMatch(resumed, /"status":"Running"/);
  const reset = (await call(`/api/jobs/${jobId}/events`, { headers: { ...accept, 'Last-Event-ID': 'gone' } })).text;
  assert.match(reset, /event: reset/);
}));

test('a callback is signed as documented', { timeout: 10_000 }, () => using({}, async ({ call, send }) => {
  const secret = 's'.repeat(32);
  let received;
  const got = new Promise((resolve) => (received = resolve));
  const listener = http.createServer(async (request, response) => {
    let body = '';
    for await (const chunk of request) body += chunk;
    response.end();
    received({ headers: request.headers, body });
  });
  await new Promise((resolve) => listener.listen(0, '127.0.0.1', resolve));
  try {
    const url = `http://127.0.0.1:${listener.address().port}/tutti`;
    const { jobId } = (await send(draft({ callback: { url, secret } }))).body;
    await call(`/api/jobs/${jobId}`);
    const { headers, body } = await got;
    const [, t, v1] = /^t=(\d+),v1=([0-9a-f]{64})$/.exec(headers['tutti-signature']);
    assert.equal(v1, createHmac('sha256', secret).update(`${t}.${body}`).digest('hex'));
    assert.match(headers['tutti-delivery'], /^[0-9a-f-]{36}$/);
    assert.equal(JSON.parse(body).type, 'job.succeeded');
    assert.equal(JSON.parse(body).jobId, jobId);
  } finally {
    listener.closeAllConnections();
    listener.close();
  }
}));

test('tests in another process drive it through its control address', () => using({ control: true }, async ({ tutti, call, send }) => {
  const control = (path, body) => fetch(tutti.controlUrl + path, { method: 'POST', body: JSON.stringify(body ?? {}) }).then((r) => r.json());
  await control('/hold');
  await control('/script', [{ output: { actions: [], more: false } }]);
  const { jobId } = (await send(thinking())).body;
  assert.equal((await control('/jobs')).length, 1);
  await control('/release');
  assert.deepEqual((await call(`/api/jobs/${jobId}`)).body.result.output, { actions: [], more: false });
}));
