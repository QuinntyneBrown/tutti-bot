import { type Approval } from './approval';
import { type ContentFact } from './content-fact';

/** Every value and file of a request. Nothing is left out or shortened, also of a kind this screen does not know. */
export function contentFacts(approval: Approval): ContentFact[] {
  const facts = Object.entries(approval.values).map(([name, value]) => ({
    term: termOf(name),
    text: textOf(value),
  }));
  return approval.files.length === 0
    ? facts
    : [
        ...facts,
        {
          term: 'Files',
          text: approval.files.map((file) => `${file.name} · ${sizeOf(file.size)}`).join('\n'),
        },
      ];
}

/** "watchItemIds" reads "Watch item ids". */
function termOf(name: string): string {
  const words = name.replace(/([a-z])([A-Z])/g, '$1 $2').toLowerCase();
  return words.charAt(0).toUpperCase() + words.slice(1);
}

function textOf(value: unknown): string {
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
