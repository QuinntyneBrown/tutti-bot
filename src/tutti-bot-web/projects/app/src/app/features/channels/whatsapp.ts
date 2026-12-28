/** The WhatsApp link as the host knows it. */
export interface WhatsApp {
  readonly ownerNumber: string | null;
  readonly state: 'notRunning' | 'disconnected' | 'pairing' | 'connected' | 'loggedOut';
  readonly failedNotices: number;
  readonly disconnectedAt: string | null;
  readonly linked: boolean;
  /** The text of the code to scan, while one is offered. */
  readonly code: string | null;
  /** How pairing ended without a link. */
  readonly ended: 'expired' | 'unreachable' | null;
  /** Until the stopped helper is started again. */
  readonly restartsInSeconds: number | null;
  /** When the owner last wrote. */
  readonly lastMessageAt: string | null;
  /** How many messages of others were dropped. */
  readonly dropped: number;
  /** The bot that answers what names none; null while there is no bot. */
  readonly defaultBot: string | null;
  /** Another one, to show how it is addressed. */
  readonly otherBot: string | null;
}
