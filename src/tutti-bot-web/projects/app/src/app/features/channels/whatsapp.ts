/** The WhatsApp link as the host knows it. */
export interface WhatsApp {
  readonly ownerNumber: string | null;
  readonly state: 'notRunning' | 'disconnected' | 'pairing' | 'connected' | 'loggedOut';
  readonly linked: boolean;
  /** The text of the code to scan, while one is offered. */
  readonly code: string | null;
  /** How pairing ended without a link. */
  readonly ended: 'expired' | 'unreachable' | null;
  /** Until the stopped helper is started again. */
  readonly restartsInSeconds: number | null;
}
