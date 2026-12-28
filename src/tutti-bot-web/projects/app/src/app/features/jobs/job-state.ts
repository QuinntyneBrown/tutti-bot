import { sinceText } from '../../shared/duration';
import { when } from '../../shared/when';
import { type Job } from './job';

/** What a job does now or how it ended, such as "Running for 4 min". */
export function jobState(job: Job, now: Date): string {
  if (job.detail) return job.detail;
  if (job.status === 'Running') {
    return job.startedAt ? `Running for ${sinceText(new Date(job.startedAt), now)}` : 'Running';
  }
  return job.endedAt ? `Ended ${when(new Date(job.endedAt), now)}` : job.status;
}
