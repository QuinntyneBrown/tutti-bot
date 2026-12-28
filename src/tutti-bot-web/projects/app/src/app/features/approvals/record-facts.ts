import { dayText } from '../../shared/day-text';
import { when } from '../../shared/when';
import { type ContentFact } from './content-fact';

const DAYS = new Set(['date', 'followUp']);

/** A shared record as it is now: each field that holds something, and who wrote it last. */
export function recordFacts(
  current: Readonly<Record<string, unknown>>,
  termOf: (name: string) => string,
): ContentFact[] {
  const { writtenBy, writtenAt, source, ...fields } = current as Record<string, string | null>;
  return [
    ...Object.entries(fields)
      .filter((field): field is [string, string] => !!field[1])
      .map(([name, value]) => ({
        term: termOf(name),
        text: DAYS.has(name) ? dayText(value) : value,
      })),
    { term: 'Written by', text: `${writtenBy}, ${when(new Date(writtenAt!))}` },
    { term: 'Source', text: source! },
  ];
}
