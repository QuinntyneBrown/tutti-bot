import { type Message } from './message';
import { type ReplyState } from './reply-state';

export interface TranscriptPage {
  readonly items: readonly Message[];
  readonly more: boolean;
  readonly reply: ReplyState;
}
