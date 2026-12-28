import { type GoalFields } from './goal-fields';

export interface Goal extends GoalFields {
  readonly id: string;
  /** The request for a change of this goal that waits for the owner. */
  readonly changeWaiting: string | null;
  /** Written after outside text was read, until the owner confirms it. */
  readonly unconfirmed: boolean;
  /** The same of one of its notes. */
  readonly unconfirmedNotes: boolean;
  /** The bot's newest progress note. */
  readonly lastNote: { readonly at: string; readonly text: string } | null;
}
