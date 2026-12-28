export type GoalStatus = 'Active' | 'Paused' | 'Done';

/** What the owner writes about a goal. */
export interface GoalFields {
  readonly title: string;
  readonly description: string;
  readonly status: GoalStatus;
  /** A date such as 2026-12-29. */
  readonly followUpOn: string | null;
}
