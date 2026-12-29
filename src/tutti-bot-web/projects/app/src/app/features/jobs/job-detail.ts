import { type Job } from './job';

/** One job in full. */
export interface JobDetail {
  readonly job: Job;
  /** Tutti's ID of the job; null while Tutti does not have it. */
  readonly tuttiId: string | null;
  /** What woke the bot that started it; null for a job that keeps memories. */
  readonly origin: 'Message' | 'Event' | 'Timer' | 'Research' | null;
  readonly wokenAt: string | null;
  readonly timeLimitSeconds: number | null;
  readonly localOnly: boolean;
  /** It asked for the same again after an answer that could not be used. */
  readonly retried: boolean;
  /** What the agent gave back. It is outside text. */
  readonly output: string | null;
  /** True when the send has been Unknown for 7+ days with no matching job ID. */
  readonly needsDecision: boolean;
}
