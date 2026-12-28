export const OUTCOMES = ['Done', 'Failed', 'Declined', 'Expired', 'Rejected'] as const;

export type ActionOutcome = (typeof OUTCOMES)[number];
