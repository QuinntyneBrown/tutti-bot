import { createInterface } from 'node:readline';
import type { Readable, Writable } from 'node:stream';
import { HostForwarder } from './host-forwarder.js';
import { parseStartLine } from './parse-start-line.js';
import { SidecarServer } from './sidecar-server.js';
import type { StartLine } from './start-line.js';
import type { WhatsAppTransport } from './whats-app-transport.js';

/** Runs one sidecar over the given streams until the input closes. */
export async function runSidecar(
  input: Readable,
  output: Writable,
  transportFor: (start: StartLine) => WhatsAppTransport,
): Promise<void> {
  const lines = createInterface({ input });
  const closed = new Promise<void>((resolve) => lines.once('close', resolve));
  const first = await new Promise<string | null>((resolve) => {
    lines.once('line', resolve);
    lines.once('close', () => resolve(null));
  });
  if (first === null) return;
  const start = parseStartLine(first);
  const transport = transportFor(start);
  const forwarder = new HostForwarder({ hostUrl: start.hostUrl, secret: start.secret });
  await transport.start((event) => forwarder.forward(event));
  const server = new SidecarServer({ secret: start.secret, transport });
  const port = await server.listen();
  output.write(`${JSON.stringify({ ready: true, port })}\n`);
  await closed;
  forwarder.close();
  await server.close();
  await transport.stop();
}
