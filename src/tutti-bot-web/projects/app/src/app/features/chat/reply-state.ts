import { type ReplyReason } from './reply-reason';

export interface ReplyState {
  readonly pending: boolean;
  readonly reason: ReplyReason | null;
  /** The reason in words. */
  readonly detail: string | null;
}
