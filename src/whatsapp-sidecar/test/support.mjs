import { createServer } from 'node:http';
import { mkdtemp, rm } from 'node:fs/promises';
import { tmpdir } from 'node:os';
import { join } from 'node:path';

/** A host that records events and answers each with the next status queued, or 202. */
export async function fakeHost(t, statuses = []) {
  const events = [];
  const server = createServer(async (request, response) => {
    let body = '';
    for await (const chunk of request) body += chunk;
    events.push({ path: request.url, authorization: request.headers.authorization, body: JSON.parse(body) });
    response.writeHead(statuses.shift() ?? 202).end();
  });
  await new Promise((resolve) => server.listen(0, '127.0.0.1', resolve));
  t.after(() => new Promise((resolve) => server.close(resolve)));
  return { url: `http://127.0.0.1:${server.address().port}`, events };
}

export async function temporaryFolder(t) {
  const folder = await mkdtemp(join(tmpdir(), 'tutti-bot-sidecar-'));
  t.after(() => rm(folder, { recursive: true, force: true }));
  return folder;
}

export async function until(holds) {
  const deadline = Date.now() + 5000;
  while (!holds()) {
    if (Date.now() > deadline) throw new Error('Timed out.');
    await new Promise((resolve) => setTimeout(resolve, 10));
  }
}
