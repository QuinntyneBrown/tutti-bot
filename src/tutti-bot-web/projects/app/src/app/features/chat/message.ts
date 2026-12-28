import { type Progress } from './progress';

export interface Message {
  readonly id: string;
  readonly sender: 'Owner' | 'Bot' | 'Host';
  readonly text: string;
  readonly at: string;
  /** It quotes something from outside, so it is data and not a fact. */
  readonly untrusted: boolean;
  /** Set on the answer to “How’s it going?”, and shown in place of the text. */
  readonly progress: Progress | null;
}
