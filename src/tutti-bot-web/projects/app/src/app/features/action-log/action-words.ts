import { type InlineStatusTone } from '@tutti/components';
import { type ActionOutcome } from './action-outcome';
import { type ActionRow } from './action-row';

const TONES: Readonly<Record<ActionOutcome, InlineStatusTone>> = {
  Done: 'success',
  Failed: 'danger',
  Declined: 'neutral',
  Expired: 'warning',
  Rejected: 'danger',
};

export const toneOf = (outcome: ActionOutcome): InlineStatusTone => TONES[outcome];

export function titleOf({ title, outcome }: Pick<ActionRow, 'title' | 'outcome'>): string {
  if (!title) return 'Redacted';
  return outcome === 'Rejected' ? `Rejected: ${title}` : title;
}

/** An action that ended before the log kept the policy says nothing of it. */
export function policyOf({ policy, outcome }: Pick<ActionRow, 'policy' | 'outcome'>): string {
  return policy ?? (outcome === 'Rejected' ? 'Rejected before policy' : '');
}
