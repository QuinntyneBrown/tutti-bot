import type { ConnectionState } from './connection-state.js';

/** What the sidecar tells the host, at `POST /sidecar/events`. */
export type SidecarEvent =
  | {
      type: 'message';
      id: string;
      from: string;
      chat: string;
      fromMe: boolean;
      group: boolean;
      text: string;
      at: string;
    }
  | { type: 'status'; state: ConnectionState; at: string }
  | { type: 'qr'; code: string; expiresAt: string };
