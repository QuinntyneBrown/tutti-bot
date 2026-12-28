import { type ReplyReason } from './reply-reason';

export interface ReplyState {
  readonly pending: boolean;
  readonly reason: ReplyReason | null;
  /** The reason in words. */
  readonly detail: string | null;
  /** Set while Tutti says why it has not started the job: since when it has it. */
  readonly queuedSince: string | null;
}
