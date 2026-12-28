import { type Job } from './job';

/** Every unfinished job and the last ones that ended, newest first. */
export interface JobListing {
  readonly jobs: readonly Job[];
  /** Older jobs that ended are not listed. */
  readonly more: boolean;
  /** Jobs that wait until Tutti's own list can be read. */
  readonly waitForList: number;
  /** The title of a job that was too large to send. */
  readonly tooLarge: string | null;
}
