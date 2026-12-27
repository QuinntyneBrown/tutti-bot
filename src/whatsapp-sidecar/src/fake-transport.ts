import type { ConnectionState } from './connection-state.js';
import type { ConnectionStatus } from './connection-status.js';
import { NotConnectedError } from './not-connected-error.js';
import type { OutboundMessage } from './outbound-message.js';
import type { SidecarEvent } from './sidecar-event.js';
import type { WhatsAppTransport } from './whats-app-transport.js';

/** WhatsApp as a test drives it. Nothing leaves this process. */
export class FakeTransport implements WhatsAppTransport {
  readonly sent: OutboundMessage[] = [];
  private current: ConnectionStatus = { state: 'disconnected', since: new Date().toISOString() };
  private report: (event: SidecarEvent) => void = () => {};

  async start(report: (event: SidecarEvent) => void): Promise<void> {
    this.report = report;
  }

  async pair(): Promise<void> {
    this.change('pairing');
    this.report({ type: 'qr', code: 'synthetic-pairing-code', expiresAt: new Date(Date.now() + 60_000).toISOString() });
  }

  async unpair(): Promise<void> {
    this.change('loggedOut');
  }

  async send(message: OutboundMessage): Promise<void> {
    if (this.current.state !== 'connected') throw new NotConnectedError();
    this.sent.push(message);
  }

  status(): ConnectionStatus {
    return this.current;
  }

  async stop(): Promise<void> {}

  connect(): void {
    this.change('connected');
  }

  disconnect(): void {
    this.change('disconnected');
  }

  receive(event: SidecarEvent): void {
    this.report(event);
  }

  private change(state: ConnectionState): void {
    this.current = { state, since: new Date().toISOString() };
    this.report({ type: 'status', state, at: this.current.since });
  }
}
