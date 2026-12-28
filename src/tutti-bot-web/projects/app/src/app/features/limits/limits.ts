import { type LimitsFields } from './limits-fields';

export interface Limits extends LimitsFields {
  readonly dailyCalls: number;
  /** Calls the bot has used today. */
  readonly used: number;
  /** When it used the last one, or null while some are left. */
  readonly reachedAt: string | null;
  /** The wake-ups that wait for midnight. */
  readonly held: number;
}
