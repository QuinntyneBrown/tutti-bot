import type { ConnectionState } from './connection-state.js';

export interface ConnectionStatus {
  state: ConnectionState;
  since: string;
}
