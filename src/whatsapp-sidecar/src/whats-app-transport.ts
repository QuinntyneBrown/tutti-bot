import type { ConnectionStatus } from './connection-status.js';
import type { OutboundMessage } from './outbound-message.js';
import type { SidecarEvent } from './sidecar-event.js';

/** The WhatsApp connection. Baileys stands behind this, and a fake stands in for it in tests. */
export interface WhatsAppTransport {
  /** Resumes a linked account, and reports every event from now on. */
  start(report: (event: SidecarEvent) => void): Promise<void>;
  pair(): Promise<void>;
  unpair(): Promise<void>;
  send(message: OutboundMessage): Promise<void>;
  status(): ConnectionStatus;
  stop(): Promise<void>;
}
