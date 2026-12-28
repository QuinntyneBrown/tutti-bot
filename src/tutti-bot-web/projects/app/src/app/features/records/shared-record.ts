export interface SharedRecord {
  id: string;
  name: string;
  notes: string;
  kind: string | null;
  date: string | null;
  yearly: boolean;
  contactIds: string[];
  followUp: { on: string; botIds: string[] } | null;
  writer: string;
  writtenAt: string;
  source: string;
  untrusted: boolean;
}
