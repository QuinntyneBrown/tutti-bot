// A small stand-in for Tutti's client API, after docs/client-api in the Tutti repository. It covers only the
// routes the tools use. Like Tutti, it refuses unknown fields and tokens it does not know.
import { randomUUID } from 'node:crypto';
import http from 'node:http';

const DRAFT_FIELDS = ['kind', 'title', 'prompt', 'repository', 'requiredCapabilities', 'priority', 'dependsOn', 'dedupKey',
  'maxAttempts', 'localOnly', 'pushBranch', 'timeLimitSeconds', 'output', 'callback'];

export async function startTuttiDouble({ token = 'tutti_test_token', waiting } = {}) {
  const jobs = new Map();
  const requests = [];
  const server = http.createServer(async (request, response) => {
    let text = '';
    for await (const chunk of request) text += chunk;
    const body = text ? JSON.parse(text) : null;
    requests.push({ method: request.method, path: request.url, headers: request.headers, body });
    const send = (status, value) => {
      response.writeHead(status, { 'Content-Type': 'application/json' });
      response.end(JSON.stringify(value));
    };
    if (request.headers.authorization !== `Bearer ${token}`) return send(401, { title: 'This token is not valid.' });
    if (request.url === '/api/client') return send(200, { id: randomUUID(), name: 'Test client' });
    if (request.method === 'POST' && request.url === '/api/jobs') {
      if (Object.keys(body).some((field) => !DRAFT_FIELDS.includes(field)) || !body.kind || !body.title || !body.prompt) {
        return send(400, { title: 'The job draft is not valid' });
      }
      const jobId = randomUUID();
      jobs.set(jobId, { draft: body, created: Date.now(), cancelled: false });
      return send(202, { jobId, status: 'Queued', deduplicated: false });
    }
    const [, jobId, cancel] = /^\/api\/jobs\/([^/]+)(\/cancel)?$/.exec(request.url) ?? [];
    const job = jobs.get(jobId);
    if (!job) return send(404, { title: 'No such job' });
    if (cancel) {
      job.cancelled = true;
      return send(200, { jobId, status: 'Cancelled', cancelRequested: true });
    }
    const at = (offset) => new Date(job.created + offset).toISOString();
    if (waiting) return send(200, { jobId, status: 'Queued', createdAt: at(0), waiting });
    return send(200, {
      jobId, status: 'Succeeded', createdAt: at(0), startedAt: at(1500), completedAt: at(4000),
      result: { output: { action: 'notify_owner', reason: 'Below the target price' } },
    });
  });
  await new Promise((resolve) => server.listen(0, '127.0.0.1', resolve));
  return {
    url: `http://127.0.0.1:${server.address().port}`,
    token,
    jobs,
    requests,
    close: () => new Promise((resolve) => { server.closeAllConnections(); server.close(resolve); }),
  };
}
