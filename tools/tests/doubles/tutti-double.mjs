// A stand-in for Tutti's client API, after docs/client-api in the Tutti repository at commit c85fea32: the
// routes, statuses, waiting reasons, the idempotency key period, the job event stream, signed callbacks,
// limits and failures. Like Tutti, it refuses unknown fields and tokens it does not know.
import { randomUUID } from 'node:crypto';
import http from 'node:http';
import { startControl } from './tutti/control.mjs';
import { refusal } from './tutti/draft-rules.mjs';
import { eventStreams } from './tutti/event-stream.mjs';
import { ENDED, jobBook } from './tutti/job-book.mjs';
import { scriptedAgent } from './tutti/scripted-agent.mjs';

export async function startTuttiDouble({ token = 'tutti_test_token', waiting, control = false } = {}) {
  const book = jobBook({ agent: scriptedAgent(), waiting });
  const stream = eventStreams(book);
  const client = { id: randomUUID(), name: 'Test client' };
  const requests = [];
  const faults = [];

  async function handle(request, response) {
    let raw = '';
    for await (const chunk of request) raw += chunk;
    const body = raw ? JSON.parse(raw) : null;
    requests.push({ method: request.method, path: request.url, headers: request.headers, body });
    const send = (status, value, headers = {}) => {
      response.writeHead(status, { 'Content-Type': 'application/json', ...headers });
      response.end(JSON.stringify(value));
    };
    const problem = (status, title, extra = {}, headers = {}) => send(status, { title, ...extra }, headers);

    const fault = faults[0];
    if (fault?.kind === 'status') {
      faults.shift();
      return problem(fault.status, `Injected ${fault.status}`, {}, fault.status === 429 ? { 'Retry-After': '60' } : {});
    }
    if (request.headers.authorization !== `Bearer ${token}`) return problem(401, 'This token is not valid.');

    const url = new URL(request.url, 'http://x');
    if (request.method === 'GET' && url.pathname === '/api/client') return send(200, client);
    if (url.pathname === '/api/jobs' && request.method === 'POST') {
      const invalid = refusal(body);
      if (invalid) return problem(400, invalid);
      const made = book.create(body, request.headers['idempotency-key'], raw);
      if (made.reused) return problem(422, 'This key was used for another body', { code: 'idempotency-key-reused' });
      if (faults[0]?.kind === 'lose-reply') {
        faults.shift();
        return request.socket.destroy();
      }
      const waits = book.waiting();
      return send(202, { jobId: made.job.id, status: made.job.status, deduplicated: made.deduplicated, ...(waits ? { waiting: waits } : {}) },
        { Location: `/api/jobs/${made.job.id}`, ...(made.deduplicated ? { 'Idempotency-Replayed': 'true' } : {}) });
    }
    if (url.pathname === '/api/jobs' && request.method === 'GET') {
      const status = url.searchParams.get('status');
      const q = url.searchParams.get('q')?.toLowerCase();
      const limit = Math.min(200, Number(url.searchParams.get('limit') ?? 50));
      const items = [...book.jobs.values()].reverse().filter((job) =>
        (!status || (status === 'active' ? !ENDED.includes(job.status) : status === 'done' ? ENDED.includes(job.status) : job.status.toLowerCase() === status))
        && (!q || job.draft.title.toLowerCase().includes(q)));
      return send(200, { items: items.slice(0, limit).map(book.summary), total: items.length });
    }
    const [, jobId, action] = /^\/api\/jobs\/([^/]+)(?:\/(cancel|events|output|artifacts))?$/.exec(url.pathname) ?? [];
    const job = book.jobs.get(jobId);
    if (!job) return problem(404, 'No such job');
    if (action === 'cancel' && request.method === 'POST') {
      return book.cancel(job)
        ? send(200, { jobId, status: job.status, cancelRequested: true })
        : problem(409, 'The job has already finished');
    }
    if (request.method !== 'GET') return problem(404, 'No such route');
    if (action === 'events') {
      if (request.headers.accept !== 'text/event-stream') return send(200, job.events.map((event) => event.data));
      return stream(request, response, job) || problem(429, 'Too many open streams');
    }
    if (action === 'output') {
      response.writeHead(200, { 'Content-Type': 'text/plain' });
      return response.end(job.result?.summary ?? '');
    }
    if (action === 'artifacts') return send(200, []);
    return send(200, book.detail(book.progress(job)));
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
    script: book.script,
    hold: book.hold,
    release: book.release,
    wait: book.wait,
    advance: book.advance,
    /** `{ kind: 'lose-reply' }` drops the next create's answer; `{ kind: 'status', status }` answers the next request so. */
    fault: (fault) => { faults.push(fault); },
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
