import { type Approval } from './approval';

/** What the button that approves a request of each kind says. */
const LABELS: Readonly<Record<string, string>> = {
  'message.owner': 'Approve and send',
  'research.run': 'Approve research',
  'photos.edit': 'Approve edit',
  'records.delete': 'Approve deletion',
  'goal.change': 'Approve change',
  'job.run': 'Approve job',
  'email.send': 'Approve and send',
};

export function approveLabelOf(approval: Approval): string {
  return LABELS[approval.kind] ?? 'Approve';
}
