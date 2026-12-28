import { type ActionRow } from './action-row';

/** Everything the log keeps of one action. */
export interface ActionEntry {
  readonly row: ActionRow;
  /** Null, as `values`, when it was redacted with its bot. */
  readonly reason?: string | null;
  readonly values?: Readonly<Record<string, unknown>> | null;
  /** Null when the owner was not asked. */
  readonly decision?: 'Approved' | 'Declined' | 'Expired' | null;
  /** Where the owner answered. */
  readonly channel?: 'Ui' | 'WhatsApp' | null;
  readonly decidedAt?: string | null;
  /** Why it was rejected, or how an outside action ended. */
  readonly detail?: string | null;
  readonly proposedAt?: string | null;
}
