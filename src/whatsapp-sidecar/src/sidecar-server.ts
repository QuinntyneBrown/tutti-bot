import { createHash, timingSafeEqual } from 'node:crypto';
import { createServer, type IncomingMessage, type Server, type ServerResponse } from 'node:http';
import type { AddressInfo } from 'node:net';
import { NotConnectedError } from './not-connected-error.js';
import type { OutboundMessage } from './outbound-message.js';
import type { WhatsAppTransport } from './whats-app-transport.js';

const LARGEST_BODY = 256 * 1024;
const digest = (text: string) => createHash('sha256').update(text).digest();

/** The host's way in: JSON over HTTP on the loopback interface, with this run's secret. */
export class SidecarServer {
  private readonly server: Server;
  private readonly deliveries = new Map<string, Promise<void>>();

  constructor(
    private readonly options: {
      secret: string;
      transport: WhatsAppTransport;
      peerAddress?: (request: IncomingMessage) => string | undefined;
    },
  ) {
    this.server = createServer((request, response) => {
      this.answer(request, response).catch(() => this.reply(response, 502));
    });
  }

  async listen(): Promise<number> {
    await new Promise<void>((resolve) => this.server.listen(0, '127.0.0.1', resolve));
    return (this.server.address() as AddressInfo).port;
  }

  async close(): Promise<void> {
    this.server.closeAllConnections();
    await new Promise((resolve) => this.server.close(resolve));
  }

  private async answer(request: IncomingMessage, response: ServerResponse): Promise<void> {
    const peer = (this.options.peerAddress ?? ((incoming) => incoming.socket.remoteAddress))(request);
    const { port } = this.server.address() as AddressInfo;
    if (!['127.0.0.1', '::1', '::ffff:127.0.0.1'].includes(peer ?? '') || request.headers.host !== `127.0.0.1:${port}`) {
      return this.reply(response, 403);
    }
    if (!timingSafeEqual(digest(request.headers.authorization ?? ''), digest(`Bearer ${this.options.secret}`))) {
      return this.reply(response, 401);
    }
    const { transport } = this.options;
    switch (`${request.method} ${request.url}`) {
      case 'GET /status':
        return this.reply(response, 200, transport.status());
      case 'POST /pair':
        await transport.pair();
        return this.reply(response, 202);
      case 'POST /unpair':
        await transport.unpair();
        return this.reply(response, 202);
      case 'POST /send':
        return this.send(request, response);
      default:
        return this.reply(response, 404);
    }
  }

  private async send(request: IncomingMessage, response: ServerResponse): Promise<void> {
    const chunks: Buffer[] = [];
    let length = 0;
    // Read to the end even when too large, so that the answer reaches the caller.
    for await (const chunk of request) {
      length += chunk.length;
      if (length <= LARGEST_BODY) chunks.push(chunk);
    }
    if (length > LARGEST_BODY) return this.reply(response, 413);
    const message = this.parse(Buffer.concat(chunks).toString());
    if (!message) return this.reply(response, 400);
    let delivery = this.deliveries.get(message.deliveryId);
    if (!delivery) {
      delivery = this.options.transport.send(message);
      this.deliveries.set(message.deliveryId, delivery);
      // A failure is forgotten, so that the host can try the delivery again.
      delivery.catch(() => this.deliveries.delete(message.deliveryId));
    }
    try {
      await delivery;
    } catch (error) {
      return this.reply(response, error instanceof NotConnectedError ? 409 : 502);
    }
    this.reply(response, 200);
  }

  private parse(body: string): OutboundMessage | null {
    try {
      const value = JSON.parse(body) as Record<string, unknown>;
      const { deliveryId, messageId, to, text } = value;
      return [deliveryId, messageId, to, text].every((field) => typeof field === 'string' && field)
        ? ({ deliveryId, messageId, to, text } as OutboundMessage)
        : null;
    } catch {
      return null;
    }
  }

  private reply(response: ServerResponse, status: number, body?: unknown): void {
    if (response.headersSent) return;
    response.writeHead(status, body === undefined ? {} : { 'content-type': 'application/json' });
    response.end(body === undefined ? undefined : JSON.stringify(body));
  }
}
