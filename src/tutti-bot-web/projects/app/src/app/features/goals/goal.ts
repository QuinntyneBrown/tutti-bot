import { type GoalFields } from './goal-fields';

export interface Goal extends GoalFields {
  readonly id: string;
  /** The request for a change of this goal that waits for the owner. */
  readonly changeWaiting: string | null;
  /** The bot's newest progress note. */
  readonly lastNote: { readonly at: string; readonly text: string } | null;
}
