import { type JobStatus } from '@tutti/components';

export const hasEnded = ({ status }: Job) => !['Blocked', 'Queued', 'Running'].includes(status);

/** A job that a bot sent to Tutti, or is about to. */
export interface Job {
  readonly id: string;
  readonly bot: string;
  /** Such as "think" or "research". */
  readonly kind: string;
  readonly title: string;
  readonly status: JobStatus;
  /** Why it waits or how it ended; null when the times say it all. */
  readonly detail: string | null;
  readonly sentAt: string | null;
  readonly startedAt: string | null;
  readonly endedAt: string | null;
  readonly runMs: number | null;
}
