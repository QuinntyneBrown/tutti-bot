// The sidecar with a fake WhatsApp behind it: the real protocol code, and controls for a test. It writes the
// address of its controls to fake-control.json in its state folder. Build the sidecar first.
import { mkdir, writeFile } from 'node:fs/promises';
import { createServer } from 'node:http';
import { join } from 'node:path';
import { FakeTransport } from '../../src/whatsapp-sidecar/dist/fake-transport.js';
import { runSidecar } from '../../src/whatsapp-sidecar/dist/run-sidecar.js';

const transport = new FakeTransport();
const current = transport.status.bind(transport);
let silent = false;
transport.status = () => silent ? {} : current();
let control;

await runSidecar(process.stdin, process.stdout, (start) => {
  control = createServer(async (request, response) => {
    let body = '';
    for await (const chunk of request) body += chunk;
    if (request.url === '/silence') silent = true;
    if (request.url === '/resume') silent = false;
    if (request.url === '/connect') transport.connect();
    if (request.url === '/disconnect') transport.disconnect();
    if (request.url === '/receive') transport.receive(JSON.parse(body));
    // Answer first: a caller that lost the answer would ask again, and stop the next one too.
    if (request.url === '/exit') return response.end('{}', () => process.exit(1));
    response.end(JSON.stringify({ pid: process.pid, sent: transport.sent, state: transport.status().state }));
  });
  control.listen(0, '127.0.0.1', async () => {
    const url = `http://127.0.0.1:${control.address().port}`;
    await mkdir(start.stateDir, { recursive: true });
    await writeFile(join(start.stateDir, 'fake-control.json'), JSON.stringify({ url, pid: process.pid }));
  });
  return transport;
});
process.exit(0);
