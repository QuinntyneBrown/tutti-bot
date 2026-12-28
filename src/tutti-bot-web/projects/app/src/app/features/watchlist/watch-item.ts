import { type Price } from './price';
import { type PriceReading } from './price-reading';

export interface WatchItem {
  readonly id: string;
  readonly description: string;
  readonly url: string | null;
  readonly interval: 'Hourly' | 'Daily' | 'Weekly';
  readonly nextCheckAt: string;
  readonly target: Price | null;
  /** Written after outside text was read, until the owner confirms it. */
  readonly unconfirmed: boolean;
  /** The last price is at or below the target. */
  readonly atTarget: boolean;
  /** The newest first. */
  readonly prices: readonly PriceReading[];
}
