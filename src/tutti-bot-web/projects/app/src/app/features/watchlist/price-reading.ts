import { type Price } from './price';

export interface PriceReading extends Price {
  readonly id: string;
  readonly readAt: string;
  /** The address of the page it was read from. */
  readonly source: string;
}
