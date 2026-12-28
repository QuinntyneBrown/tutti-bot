import { type ActionRow } from './action-row';

/** One page of the entries that match, 50 at most. */
export interface ActionListing {
  readonly items: readonly ActionRow[];
  /** From 1; the last one when a later page was asked for. */
  readonly page: number;
  readonly total: number;
}
