import { type Approval } from './approval';

/** What the screens call a request of each kind. An unlisted kind goes by its own name. */
const KINDS: Readonly<Record<string, { title: string; approve: string }>> = {
  'message.owner': { title: 'Send you a message', approve: 'Approve and send' },
  'research.run': { title: 'Research a question', approve: 'Approve research' },
  'photos.edit': { title: 'Edit photos', approve: 'Approve edit' },
  'watchlist.add': { title: 'Watch something new', approve: 'Approve' },
  'watchlist.update': { title: 'Change a watched item', approve: 'Approve' },
  'records.query': { title: 'Look something up', approve: 'Approve' },
  'records.write': { title: 'Write a record', approve: 'Approve' },
  'records.delete': { title: 'Delete a record', approve: 'Approve deletion' },
  'goal.progress': { title: 'Note progress on a goal', approve: 'Approve' },
  'goal.change': { title: 'Change a goal', approve: 'Approve change' },
  'job.run': { title: 'Run a general job', approve: 'Approve job' },
  'email.send': { title: 'Send an email', approve: 'Approve and send' },
  'account.signup': { title: 'Sign up for an account', approve: 'Approve' },
  'money.spend': { title: 'Spend money', approve: 'Approve' },
};

export function titleOf(approval: Approval): string {
  const title = KINDS[approval.kind]?.title ?? approval.kind;
  const { subject } = approval.values;
  return typeof subject === 'string' ? `${title}: ${subject}` : title;
}

export function approveLabelOf(approval: Approval): string {
  return KINDS[approval.kind]?.approve ?? 'Approve';
}
