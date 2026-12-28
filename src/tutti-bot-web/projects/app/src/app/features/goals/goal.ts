import { type GoalFields } from './goal-fields';

export interface Goal extends GoalFields {
  readonly id: string;
  /** The bot's newest progress note. */
  readonly lastNote: { readonly at: string; readonly text: string } | null;
}
