import { type Approval } from './approval';
import { type ContentFact } from './content-fact';
import { recordFacts } from './record-facts';

/** Every value and file of a request. Nothing is left out or shortened, also of a kind this screen does not know. */
export function contentFacts(approval: Approval): ContentFact[] {
  // The record says itself what would go; its type and ID in the values add nothing.
  if (approval.kind === 'records.delete' && approval.current) {
    return recordFacts(approval.current, termOf);
  }
  const isEmail = approval.kind === 'email.send';
  const facts = [
    ...(approval.current ? [{ term: 'Now', text: linesOf(approval.current) }] : []),
    ...Object.entries(approval.values).map(([name, value]) => ({
      term: isEmail && name === 'attachments' ? 'Taken from' : termOf(name),
      text: textOf(value),
    })),
    ...(approval.kind === 'research.run'
      ? [
          {
            term: 'Sent to',
            text: 'A restricted research job. No memories, contacts or chats are included.',
          },
        ]
      : []),
  ];
  return approval.files.length === 0
    ? facts
    : [
        ...facts,
        {
          term: isEmail ? 'Attachments' : 'Files',
          text: approval.files.map((file) => `${file.name} · ${sizeOf(file.size)}`).join('\n'),
        },
      ];
}

/** A line for each field that holds something, such as what an action would change. */
export function linesOf(current: Readonly<Record<string, unknown>>): string {
  return Object.entries(current)
    .filter(([, value]) => value !== null && value !== '')
    .map(([name, value]) => `${termOf(name)}: ${textOf(value)}`)
    .join('\n');
}

/** "watchItemIds" reads "Watch item ids". */
function termOf(name: string): string {
  const words = name.replace(/([a-z])([A-Z])/g, '$1 $2').toLowerCase();
  return words.charAt(0).toUpperCase() + words.slice(1);
}

function textOf(value: unknown): string {
  if (value === null) return 'None';
  if (typeof value === 'string') return value;
  if (Array.isArray(value) && value.every((item) => typeof item !== 'object'))
    return value.join('\n');
  return JSON.stringify(value, null, 2);
}

function sizeOf(bytes: number): string {
  if (bytes < 1000) return `${bytes} bytes`;
  return bytes < 1_000_000
    ? `${Math.round(bytes / 1000)} KB`
    : `${(bytes / 1_000_000).toFixed(1)} MB`;
}
