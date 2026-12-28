// The Tutti double against the client API that client-api-contract.json records from Tutti's own document.
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import test from 'node:test';
import { startTuttiDouble } from './doubles/tutti-double.mjs';

const contract = JSON.parse(readFileSync(new URL('./client-api-contract.json', import.meta.url)));
const NOBODY = '00000000-0000-4000-8000-000000000000';
const PROBLEM = { content: { 'application/problem+json': { $ref: 'Problem' } } };
const KINDS = {
  string: (v) => typeof v === 'string', integer: Number.isInteger, number: (v) => typeof v === 'number',
  boolean: (v) => typeof v === 'boolean', array: Array.isArray,
  object: (v) => v !== null && typeof v === 'object' && !Array.isArray(v),
};

/** What of `value` does not fit `schema`, as paths; only the keywords the recorded contract uses. */
function misfits(schema, value, at = '$') {
  if (schema.$ref) return misfits(contract.schemas[schema.$ref], value, at);
  if (schema.type && !KINDS[schema.type](value)) return [`${at} is not ${schema.type}`];
  if (schema.enum && !schema.enum.includes(value)) return [`${at} is ${value}`];
  if (schema.pattern && !new RegExp(schema.pattern).test(value)) return [`${at} does not match`];
  if (schema.format === 'uuid' && !/^[0-9a-f-]{36}$/.test(value)) return [`${at} is no ID`];
  if (schema.format === 'date-time' && Number.isNaN(Date.parse(value))) return [`${at} is no time`];
  if (Array.isArray(value)) return value.flatMap((item, i) => (schema.items ? misfits(schema.items, item, `${at}[${i}]`) : []));
  if (!KINDS.object(value)) return [];
  const known = schema.properties ?? {};
  return [
    ...(schema.required ?? []).filter((name) => !(name in value)).map((name) => `${at}.${name} is missing`),
    ...Object.entries(value).flatMap(([name, item]) => known[name] ? misfits(known[name], item, `${at}.${name}`)
      : schema.additionalProperties === false ? [`${at}.${name} is not documented`] : []),
  ];
}

const events = (text) => text.split('\n\n').filter((block) => block.includes('event: ')).map((block) => ({
  id: /^id: (.*)$/m.exec(block)?.[1], type: /^event: (.*)$/m.exec(block)[1], data: JSON.parse(/^data: (.*)$/m.exec(block)[1]),
}));

const draft = (extra = {}) => ({ kind: 'custom', title: 'Synthetic job', prompt: 'Say hello.', ...extra });

async function using(body) {
  const tutti = await startTuttiDouble();
  const seen = new Set();
  /** Sends a request and checks the answer against the route's documented answer for that status. */
  const call = async (route, { id, part, query = '', body: sent, raw, headers = {}, status } = {}) => {
    const [method, path] = route.split(' ');
    const response = await fetch(tutti.url + path.replace('{id}', id).replace('{artifactId}', part) + query, {
      method, headers: { Authorization: `Bearer ${tutti.token}`, ...headers }, body: raw ?? (sent && JSON.stringify(sent)),
    });
    const text = await response.text();
    assert.equal(response.status, status, `${route} answered ${response.status}: ${text.slice(0, 200)}`);
    const documented = contract.routes[route].problems.includes(status) ? PROBLEM : contract.routes[route][status];
    assert.ok(documented, `${route} does not document ${status}`);
    if (status === 401) assert.ok(response.headers.get('www-authenticate'));
    const type = response.headers.get('content-type').split(';')[0];
    assert.ok(documented.content[type], `${route} ${status} answered ${type}`);
    for (const name of documented.headers ?? []) assert.ok(response.headers.get(name), `${route} ${status} has no ${name}`);
    const schema = documented.content[type];
    if (schema.events) {
      const said = events(text);
      for (const { type: name, data } of said) assert.deepEqual(misfits(schema.events[name], data), [], `${route} ${name}`);
      seen.add(`${route} ${status} ${type}`);
      return { events: said, headers: response.headers, text };
    }
    const answer = type.includes('json') ? JSON.parse(text) : text;
    assert.deepEqual(misfits(schema, answer), [], `${route} ${status}`);
    seen.add(`${route} ${status}`);
    return { body: answer, headers: response.headers };
  };
  try {
    await body({ tutti, call, seen, send: (extra, more) => call('POST /api/jobs', { body: draft(extra), status: 202, ...more }) });
  } finally {
    await tutti.close();
  }
}

// Traces to: L2-071
test('every documented route answers as docs/client-api says', () => using(async ({ tutti, call, send, seen }) => {
  await call('GET /api/client', { status: 200 });
  const { body: { jobId: id } } = await send({
    title: 'Count the invoices', timeLimitSeconds: 600, requiredCapabilities: ['gpu'], localOnly: true,
    callback: { url: 'http://127.0.0.1:9/', secret: 's'.repeat(16) },
  }, { headers: { 'Idempotency-Key': 'invoices-2026-12' } });
  const { body: job } = await call('GET /api/jobs/{id}', { id, status: 200 });
  assert.equal(job.status, 'Succeeded');
  assert.equal(job.idempotencyKey, 'invoices-2026-12');
  assert.equal(JSON.stringify(job).includes('s'.repeat(16)), false);
  const page = await call('GET /api/jobs', { query: '?q=count%20the&kind=custom&place=local-only&within=5', status: 200 });
  assert.equal(page.body.total, 1);
  const stream = { Accept: 'text/event-stream' };
  assert.equal((await call('GET /api/jobs/{id}/events', { id, status: 200, headers: stream })).events.at(-1).type, 'end');
  assert.equal((await call('GET /api/jobs/{id}/events', { id, status: 200 })).body[0].type, 'JobCreated');
  assert.deepEqual((await call('GET /api/jobs/{id}/output', { id, status: 200, headers: stream })).events.map((e) => e.type), ['snapshot', 'end']);
  assert.equal((await call('GET /api/jobs/{id}/output', { id, status: 200 })).body, 'Scripted answer\n');
  assert.deepEqual((await call('GET /api/jobs/{id}/artifacts', { id, status: 200 })).body, []);
  await call('GET /api/jobs/{id}/artifacts/{artifactId}', { id, part: NOBODY, status: 404 });
  await call('POST /api/jobs/{id}/cancel', { id, status: 409 });
  tutti.hold();
  const running = (await send()).body.jobId;
  await call('GET /api/jobs/{id}', { id: running, status: 200 });
  const cancelled = await call('POST /api/jobs/{id}/cancel', { id: running, status: 202 });
  assert.deepEqual([cancelled.body.status, cancelled.body.cancelRequested], ['Running', true]);
  assert.equal((await call('GET /api/jobs/{id}', { id: running, status: 200 })).body.status, 'Cancelled');
  // A new token may start no workflow.
  assert.deepEqual((await call('GET /api/client/workflows', { status: 200 })).body, []);
  await call('POST /api/client/workflows/{id}/runs', { id: NOBODY, body: {}, status: 404 });
  await call('GET /api/client/runs/{id}', { id: NOBODY, status: 404 });
  await call('GET /api/client/runs/{id}/events', { id: NOBODY, status: 404 });
  const routes = new Set([...seen].map((entry) => entry.split(' ').slice(0, 2).join(' ')));
  assert.deepEqual(Object.keys(contract.routes).filter((route) => !routes.has(route)), []);
  assert.deepEqual(tutti.undocumented(), []);
}));

// Traces to: L2-071
test('each documented waiting reason keeps a job queued', () => using(async ({ tutti, call, send }) => {
  for (const reason of contract.schemas.Waiting.properties.reason.enum) {
    tutti.wait({ reason, message: `A synthetic ${reason}.`, ...(reason === 'agent-limit' ? { agent: 'Claude', until: '2030-01-01T00:00:00Z' } : {}) });
    const { body } = await send();
    assert.equal(body.waiting.reason, reason);
    assert.equal((await call('GET /api/jobs/{id}', { id: body.jobId, status: 200 })).body.status, 'Queued');
  }
}));

// Traces to: L2-071
test('an unknown route or field and each limit are refused as Tutti refuses them', () => using(async ({ tutti, call, send }) => {
  const refused = async (extra) => (await call('POST /api/jobs', { body: draft(extra), status: 400 })).body;
  assert.deepEqual(Object.keys((await refused({ colour: 'red' })).errors), ['colour']);
  assert.deepEqual(Object.keys((await refused({ kind: 'dance', title: '' })).errors), ['kind', 'title']);
  for (const [field, value] of Object.entries({
    prompt: 'x'.repeat(65_537), timeLimitSeconds: 14_401, maxAttempts: 0, priority: 'urgent', requiredCapabilities: ['Has Space'],
    dependsOn: Array(33).fill(NOBODY), dedupKey: 'x'.repeat(129), localOnly: 'yes', output: { format: 'xml' },
  })) assert.deepEqual(Object.keys((await refused({ [field]: value })).errors), [field]);
  assert.equal((await refused({ dependsOn: [NOBODY] })).code, 'unknown-dependency');
  assert.equal((await refused({ callback: { url: 'http://example.com/x', secret: 'a'.repeat(32) } })).code, 'callback-url-not-local');
  const local = (await send({ localOnly: true })).body.jobId;
  await refused({ dependsOn: [local] });
  await call('POST /api/jobs', { raw: 'not JSON', status: 400 });
  await call('POST /api/jobs', { raw: JSON.stringify(draft({ prompt: 'x'.repeat(128 * 1024) })), status: 413 });
  const key = await call('POST /api/jobs', { body: draft(), headers: { 'Idempotency-Key': 'has space' }, status: 400 });
  assert.equal(key.body.code, 'idempotency-key-invalid');
  await call('GET /api/jobs', { query: '?limit=201', status: 400 });
  await call('GET /api/jobs', { query: '?status=lost', status: 400 });
  await call('GET /api/jobs/{id}', { id: NOBODY, status: 404 });
  assert.deepEqual(tutti.undocumented(), []);
  assert.equal((await fetch(`${tutti.url}/api/nodes`, { headers: { Authorization: `Bearer ${tutti.token}` } })).status, 403);
  assert.deepEqual(tutti.undocumented(), ['GET /api/nodes']);
  for (let i = 0; i < 10; i += 1) await call('GET /api/client', { headers: { Authorization: 'Bearer wrong' }, status: 401 });
  assert.equal((await call('GET /api/client', { status: 429 })).headers.get('retry-after'), '60');
  tutti.advance(61);
  await call('GET /api/client', { status: 200 });
}));

// Traces to: L2-071
test('a job waits for the jobs it depends on', () => using(async ({ tutti, call, send }) => {
  tutti.hold();
  const first = (await send()).body.jobId;
  const second = (await send({ dependsOn: [first] })).body;
  assert.equal(second.status, 'Blocked');
  assert.equal((await call('GET /api/jobs/{id}', { id: second.jobId, status: 200 })).body.status, 'Blocked');
  tutti.release();
  await call('GET /api/jobs/{id}', { id: first, status: 200 });
  assert.equal((await call('GET /api/jobs/{id}', { id: second.jobId, status: 200 })).body.status, 'Succeeded');
}));

// Traces to: L2-071
test('the list comes in pages and streams have a limit', () => using(async ({ tutti, call, send }) => {
  tutti.hold();
  const sent = [];
  for (let i = 0; i < 3; i += 1) sent.unshift((await send()).body.jobId);
  const first = (await call('GET /api/jobs', { query: '?limit=2', status: 200 })).body;
  const last = (await call('GET /api/jobs', { query: `?limit=2&cursor=${first.nextCursor}`, status: 200 })).body;
  assert.deepEqual([...first.items, ...last.items].map((job) => job.jobId), sent);
  assert.deepEqual([first.total, last.total, last.nextCursor], [3, 3, undefined]);
  const open = new AbortController();
  const stream = () => fetch(`${tutti.url}/api/jobs/${sent[0]}/events?access_token=${tutti.token}`, { headers: { Accept: 'text/event-stream' }, signal: open.signal });
  for (let i = 0; i < 20; i += 1) assert.equal((await stream()).status, 200);
  assert.equal((await stream()).status, 429);
  open.abort();
}));

// Traces to: L2-029, L2-071
test('after a key expires and a reset the history is replayed as documented', () => using(async ({ tutti, call, send }) => {
  const headers = { 'Idempotency-Key': 'key-1' };
  const first = (await send({}, { headers })).body;
  assert.equal((await send({}, { headers })).body.deduplicated, true);
  assert.equal((await call('POST /api/jobs', { body: draft({ prompt: 'Other' }), headers, status: 422 })).body.code, 'idempotency-key-reused');
  tutti.advance(24 * 3600 + 1);
  assert.notEqual((await send({}, { headers })).body.jobId, first.jobId);
  const read = (extra, query) => call('GET /api/jobs/{id}/events', { id: first.jobId, query, status: 200, headers: { Accept: 'text/event-stream', ...extra } });
  const whole = (await read()).events;
  assert.deepEqual(whole.map((e) => e.type), ['status', 'status', 'output', 'status', 'end']);
  assert.deepEqual((await read({ 'Last-Event-ID': whole[1].id })).events, whole.slice(2));
  assert.deepEqual((await read({}, `?include=status&lastEventId=${whole[1].id}`)).events.map((e) => e.type), ['status', 'end']);
  assert.deepEqual((await read({ 'Last-Event-ID': 'gone' })).events, [{ id: undefined, type: 'reset', data: {} }, ...whole]);
}));
