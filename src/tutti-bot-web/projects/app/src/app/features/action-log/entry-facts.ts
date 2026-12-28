import { linesOf } from '../approvals/content-facts';
import { type ActionEntry } from './action-entry';
import { policyOf } from './action-words';

const REDACTED = 'Redacted: this bot was deleted.';
const ENDINGS: Readonly<Record<string, string>> = {
  Unclear: 'It isn’t known whether it was done.',
  NotDone: 'It certainly wasn’t done.',
};

/** An entry in terms and texts. */
export function entryFacts(entry: ActionEntry) {
  const { row, reason, values, detail, proposedAt } = entry;
  const redacted = !row.title;
  return [
    { term: 'Bot', text: row.bot ?? 'Deleted bot' },
    { term: 'Reason', text: redacted ? REDACTED : reason || 'None given' },
    { term: 'Content', text: redacted ? REDACTED : linesOf(values ?? {}) || 'None' },
    { term: 'Policy', text: policyOf(row) || 'Not recorded' },
    { term: 'Your decision', text: decisionOf(entry) },
    ...(row.outcome === 'Rejected' && detail
      ? [{ term: 'Why it was rejected', text: detail }]
      : []),
    ...(detail && ENDINGS[detail] ? [{ term: 'How it ended', text: ENDINGS[detail] }] : []),
    { term: 'Proposed', text: proposedAt ? exact(proposedAt) : 'Not recorded', mono: true },
    { term: 'Ended', text: exact(row.endedAt), mono: true },
  ];
}

function decisionOf({ decision, channel, decidedAt }: ActionEntry): string {
  if (!decision) return 'Not offered';
  if (decision === 'Expired') return 'No answer in time';
  const place = channel ? ` in ${channel === 'Ui' ? 'this app' : channel}` : '';
  const time = decidedAt
    ? `, ${new Date(decidedAt).toLocaleTimeString('en-GB', { hour: '2-digit', minute: '2-digit' })}`
    : '';
  return `${decision}${place}${time}`;
}

/** "27 Dec 2026 14:06:02" */
function exact(at: string): string {
  const date = new Date(at);
  const day = date.toLocaleDateString('en-GB', { day: 'numeric', month: 'short', year: 'numeric' });
  return `${day} ${date.toLocaleTimeString('en-GB')}`;
}
