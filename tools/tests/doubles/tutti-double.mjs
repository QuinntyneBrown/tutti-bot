// A stand-in for Tutti's client API, after docs/client-api in the Tutti repository at commit c85fea32: the
// routes, statuses, waiting reasons, the idempotency key period, the event streams, signed callbacks, limits
// and failures. tools/tests/tutti-contract.test.mjs holds it to that document. One thing is left to the
// test: a scripted answer is not checked against the draft's schema, so that a host's own check can be seen.
import { randomUUID } from 'node:crypto';
import http from 'node:http';
import { startControl } from './tutti/control.mjs';
import { refusal } from './tutti/draft-rules.mjs';
import { eventStreams } from './tutti/event-stream.mjs';
import { jobBook } from './tutti/job-book.mjs';
import { listJobs } from './tutti/list-query.mjs';
import { scriptedAgent } from './tutti/scripted-agent.mjs';

const MAX_BODY = 128 * 1024;
const KEY = /^[A-Za-z0-9._:-]{1,128}$/;
const SIGN_INS = 10;
const JOB = /^\/api\/jobs\/([^/]+)(?:\/(cancel|events|output|artifacts)(?:\/([^/]+))?)?$/;
const WORKFLOW = /^\/api\/client\/(workflows\/[^/]+\/runs|runs\/[^/]+(\/events)?)$/;
const CLIENT_SCHEDULES = /^\/api\/client\/schedules(?:\/([^/]+))?$/;
const CLIENT_WORKFLOWS = /^\/api\/client\/workflows(?:\/([^/]+))?$/;

export async function startTuttiDouble({ token = 'tutti_test_token', waiting, control = false, times } = {}) {
  const client = { id: randomUUID(), name: 'Test client' };
  const book = jobBook({ agent: scriptedAgent(), waiting, client, times });
  const streams = eventStreams(book);
  const requests = [];
  const undocumented = [];
  const faults = [];
  const permissions = { schedules: false, workflows: false };
  const schedules = new Map();
  const workflows = new Map();
  let refusedAt = [];
  let stopped = false;

  async function handle(request, response) {
    if (stopped) return request.socket.destroy();
    let raw = '';
    for await (const chunk of request) raw += chunk;
    let body = null;
    try {
      body = raw ? JSON.parse(raw) : null;
    } catch {
      body = undefined;
    }
    requests.push({ method: request.method, path: request.url, headers: request.headers, body });
    const send = (status, value, headers = {}) => {
      response.writeHead(status, { 'Content-Type': 'application/json', ...headers });
      response.end(JSON.stringify(value));
    };
    const problem = (status, title, extra = {}, headers = {}) =>
      send(status, { title, status, ...extra }, { 'Content-Type': 'application/problem+json', ...headers });

    const fault = faults[0];
    if (fault?.kind === 'status') {
      faults.shift();
      return problem(fault.status, `Injected ${fault.status}`, {}, fault.status === 429 ? { 'Retry-After': `${fault.retryAfter ?? 60}` } : {});
    }
    const url = new URL(request.url, 'http://x');
    const [, jobId, action, artifact] = JOB.exec(url.pathname) ?? [];
    refusedAt = refusedAt.filter((at) => book.now() - at < 60_000);
    if (refusedAt.length >= SIGN_INS) return problem(429, 'Too many failed sign-ins', {}, { 'Retry-After': '60' });
    // Only an event stream also takes the token in its address.
    const given = request.headers.authorization ?? (action === 'events' ? `Bearer ${url.searchParams.get('access_token')}` : '');
    if (given !== `Bearer ${token}`) {
      refusedAt.push(book.now());
      return problem(401, 'This token is not valid. Ask the owner of the computer for a new one.', {}, { 'WWW-Authenticate': 'Bearer' });
    }

    const reads = request.method === 'GET';
    if (reads && url.pathname === '/api/client') {
      const info = permissions.schedules || permissions.workflows ? { ...client, permissions: { ...permissions } } : client;
      return send(200, info);
    }
    const scheduleMatch = CLIENT_SCHEDULES.exec(url.pathname);
    if (scheduleMatch) {
      if (!permissions.schedules) return problem(403, 'This client does not have schedule permission');
      const [, scheduleId] = scheduleMatch;
      if (reads && !scheduleId) {
        return send(200, [...schedules.values()].filter((s) => s.clientId === client.id).map(({ clientId: _, ...item }) => item));
      }
      if (request.method === 'POST' && !scheduleId) {
        const id = randomUUID();
        const item = { id, name: String(body?.name ?? ''), cron: String(body?.cron ?? ''), prompt: String(body?.prompt ?? ''), clientId: client.id };
        schedules.set(id, item);
        const { clientId: _, ...view } = item;
        return send(201, view);
      }
      if (request.method === 'DELETE' && scheduleId) {
        const existing = schedules.get(scheduleId);
        if (!existing) return problem(404, 'No such schedule');
        if (existing.clientId !== client.id) return problem(403, 'Schedule belongs to another client');
        schedules.delete(scheduleId);
        response.writeHead(204);
        return response.end();
      }
      return problem(405, 'Method not allowed');
    }
    const workflowMatch = CLIENT_WORKFLOWS.exec(url.pathname);
    if (workflowMatch) {
      const [, workflowId] = workflowMatch;
      if (reads && !workflowId) {
        if (!permissions.workflows) return send(200, []);
        return send(200, [...workflows.values()].filter((w) => w.clientId === client.id).map(({ clientId: _, ...item }) => item));
      }
      if (request.method === 'POST' && !workflowId) {
        if (!permissions.workflows) return problem(403, 'This client does not have workflow permission');
        const id = randomUUID();
        const steps = Array.isArray(body?.steps) ? body.steps.map(String) : [];
        const item = { id, name: String(body?.name ?? ''), steps, clientId: client.id };
        workflows.set(id, item);
        const { clientId: _, ...view } = item;
        return send(201, view);
      }
      if (request.method === 'DELETE' && workflowId) {
        if (!permissions.workflows) return problem(403, 'This client does not have workflow permission');
        const existing = workflows.get(workflowId);
        if (!existing) return problem(404, 'No such workflow');
        if (existing.clientId !== client.id) return problem(403, 'Workflow belongs to another client');
        workflows.delete(workflowId);
        response.writeHead(204);
        return response.end();
      }
      return problem(405, 'Method not allowed');
    }
    // The owner has let this token start no workflow.
    const [, workflow] = WORKFLOW.exec(url.pathname) ?? [];
    if (workflow && reads !== workflow.startsWith('workflows')) return problem(404, 'This token has no such workflow or run');
    if (url.pathname === '/api/jobs' && request.method === 'POST') return submit(request, raw, body, send, problem);
    if (url.pathname === '/api/jobs' && reads) {
      const page = listJobs(book.jobs, url.searchParams, book.now(), book.summary);
      return page ? send(200, page) : problem(400, 'The query is not valid');
    }
    if (!jobId || (action === 'cancel') === reads || (artifact && action !== 'artifacts')) {
      undocumented.push(`${request.method} ${url.pathname}`);
      return problem(403, 'A token cannot use this route');
    }
    const job = book.jobs.get(jobId);
    if (!job || artifact) return problem(404, 'No such job or file');
    const live = request.headers.accept === 'text/event-stream';
    const crowded = () => problem(429, 'Too many open streams');
    switch (action) {
      case 'cancel': {
        const { status } = job;
        return book.cancel(job)
          ? send(202, { jobId, status: status === 'Running' ? status : job.status, cancelRequested: true }, { Location: `/api/jobs/${jobId}` })
          : problem(409, 'The job has already finished');
      }
      case 'events':
        return live ? streams.events(request, response, job) || crowded() : send(200, book.history(job));
      case 'output':
        if (live) return streams.output(response, job) || crowded();
        response.writeHead(200, { 'Content-Type': 'text/plain' });
        return response.end(book.lines(job).map((line) => `${line.text}\n`).join(''));
      case 'artifacts':
        return send(200, []);
      default:
        return send(200, book.detail(book.progress(job)));
    }
  }

  function submit(request, raw, body, send, problem) {
    if (Buffer.byteLength(raw) > MAX_BODY) return problem(413, 'The body is over 128 KiB');
    const invalid = refusal(body, (id) => book.jobs.get(id));
    if (invalid) return problem(400, invalid.title, invalid);
    const key = request.headers['idempotency-key'];
    if (key !== undefined && !KEY.test(key)) return problem(400, 'The key is not valid', { code: 'idempotency-key-invalid' });
    const made = book.create(body, key, raw);
    if (made.reused) return problem(422, 'This key was used for another body', { code: 'idempotency-key-reused' });
    if (faults[0]?.kind === 'lose-reply') {
      faults.shift();
      return request.socket.destroy();
    }
    const waits = made.job.status === 'Queued' ? book.waiting() : null;
    return send(202, { jobId: made.job.id, status: made.job.status, deduplicated: made.deduplicated, ...(waits ? { waiting: waits } : {}) },
      { Location: `/api/jobs/${made.job.id}`, ...(made.deduplicated ? { 'Idempotency-Replayed': 'true' } : {}) });
  }

  const server = http.createServer((request, response) => {
    handle(request, response).catch(() => response.destroy());
  });
  await new Promise((resolve) => server.listen(0, '127.0.0.1', resolve));

  const double = {
    url: `http://127.0.0.1:${server.address().port}`,
    token,
    jobs: book.jobs,
    requests,
    streams: streams.count,
    script: book.script,
    hold: book.hold,
    release: book.release,
    wait: book.wait,
    advance: book.advance,
    say: book.say,
    /** Until `start`, no call is answered and the open streams drop, as when Tutti's service is stopped. */
    stop() {
      stopped = true;
      server.closeAllConnections();
    },
    start: () => { stopped = false; },
    /** The calls that are not in the client API, which Tutti answers with 403. */
    undocumented: () => undocumented,
    /** `{ kind: 'lose-reply' }` drops the next create's answer; `{ kind: 'status', status }` answers the next request so. */
    fault: (fault) => { faults.push(fault); },
    setPermissions({ schedules: allowSchedules = false, workflows: allowWorkflows = false } = {}) {
      permissions.schedules = Boolean(allowSchedules);
      permissions.workflows = Boolean(allowWorkflows);
    },
    seedExternal({ schedules: extSchedules = [], workflows: extWorkflows = [] } = {}) {
      const otherClient = randomUUID();
      for (const s of extSchedules) {
        const id = s.id ?? randomUUID();
        schedules.set(id, { id, name: String(s.name ?? 'External'), cron: String(s.cron ?? '0 * * * *'), prompt: String(s.prompt ?? 'External'), clientId: otherClient });
      }
      for (const w of extWorkflows) {
        const id = w.id ?? randomUUID();
        workflows.set(id, { id, name: String(w.name ?? 'External'), steps: Array.isArray(w.steps) ? w.steps.map(String) : [], clientId: otherClient });
      }
    },
    async close() {
      await controls?.close();
      server.closeAllConnections();
      await new Promise((resolve) => server.close(resolve));
    },
  };
  const controls = control ? await startControl(double) : null;
  double.controlUrl = controls?.url;
  return double;
}
