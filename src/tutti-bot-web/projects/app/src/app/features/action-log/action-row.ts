import { type ActionOutcome } from './action-outcome';

/** An entry of the action log as the list shows it. */
export interface ActionRow {
  readonly id: number;
  /** Null when the bot was deleted. */
  readonly bot?: string | null;
  /** Null when it is no kind of action that there is. */
  readonly kind?: string | null;
  /** What the action was; null when it was redacted with its bot. */
  readonly title?: string | null;
  readonly policy?: 'Run' | 'Ask' | null;
  readonly outcome: ActionOutcome;
  readonly endedAt: string;
}
