import { type WatchItem } from './watch-item';

export interface NewWatchItem {
  readonly description: string;
  readonly url: string;
  readonly interval: WatchItem['interval'];
  /** As typed. */
  readonly targetPrice: string;
  readonly currency: string;
}
