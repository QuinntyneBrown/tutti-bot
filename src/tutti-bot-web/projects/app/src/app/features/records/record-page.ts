import { type SharedRecord } from './shared-record';

export interface RecordPage {
  rows: SharedRecord[];
  remaining: number;
  bots: Record<string, string>;
  contacts: Record<string, string>;
  defaultBot: string | null;
}
