import { type Memory } from './memory';

/** One page of a bot's memories, 50 at most. */
export interface MemoryListing {
  readonly items: readonly Memory[];
  /** From 1; the last one when a later page was asked for. */
  readonly page: number;
  readonly total: number;
}
