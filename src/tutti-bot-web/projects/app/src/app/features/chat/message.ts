export interface Message {
  readonly id: string;
  readonly sender: 'Owner' | 'Bot' | 'Host';
  readonly text: string;
  readonly at: string;
  /** It quotes something from outside, so it is data and not a fact. */
  readonly untrusted: boolean;
}
