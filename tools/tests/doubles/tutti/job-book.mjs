// The double's jobs: idempotency keys, statuses, waiting reasons and the events of each job.
import { randomUUID } from 'node:crypto';
import { sendCallback } from './callbacks.mjs';

export const ENDED = ['Succeeded', 'Failed', 'Cancelled'];
const KEY_PERIOD_MS = 24 * 3600 * 1000;

export function jobBook({ agent, waiting }) {
  const jobs = new Map();
  const keys = new Map();
  let held = false;
  let waits = waiting ?? null;
  let offset = 0;
  let sequence = 0;
  const now = () => Date.now() + offset;
  const at = (job, after) => new Date(job.created + after).toISOString();

  function record(job) {
    sequence += 1;
    const data = { jobId: job.id, status: job.status, attempt: job.attempt };
    if (waits && job.status === 'Queued') data.waiting = waits;
    if (ENDED.includes(job.status) && job.result) data.result = job.result;
    const event = { id: `e-${sequence}`, data };
    job.events.push(event);
    for (const listener of job.listeners) listener(event);
  }

  function end(job, status, result) {
    job.status = status;
    job.result = result;
    record(job);
    if (job.draft.callback) void sendCallback(job, new Date(now()).toISOString());
  }

  /** A computer takes a queued job, and it ends with the scripted answer unless it is held. */
  function progress(job) {
    if (ENDED.includes(job.status) || waits) return job;
    if (job.status === 'Queued') {
      job.status = 'Running';
      job.attempt = 1;
      record(job);
    }
    if (!held) {
      const { output, status = 'Succeeded', summary = 'Scripted answer' } = job.answer;
      end(job, status, { summary, exitCode: status === 'Succeeded' ? 0 : 1, ...(output === undefined ? {} : { output }) });
    }
    return job;
  }

  return {
    jobs,
    progress,
    script: (answers) => agent.script(answers),
    hold: () => { held = true; },
    release() {
      held = false;
      for (const job of jobs.values()) if (job.draft.callback || job.listeners.size) progress(job);
    },
    wait: (reason) => { waits = reason; },
    waiting: () => waits,
    advance: (seconds) => { offset += seconds * 1000; },

    /** 202, the same job for the same key and body within 24 hours, or 422 for a key used for another body. */
    create(draft, key, raw) {
      const earlier = key && keys.get(key);
      if (earlier && now() - earlier.at < KEY_PERIOD_MS) {
        return earlier.raw === raw ? { job: earlier.job, deduplicated: true } : { reused: true };
      }
      const active = draft.dedupKey && [...jobs.values()].find((job) =>
        job.draft.dedupKey === draft.dedupKey && job.draft.kind === draft.kind && !ENDED.includes(job.status));
      if (active) return { job: active, deduplicated: true };
      const job = {
        id: randomUUID(), draft, status: 'Queued', attempt: 0, created: now(), cancelled: false,
        answer: agent.answer(draft), result: undefined, events: [], listeners: new Set(),
      };
      jobs.set(job.id, job);
      if (key) keys.set(key, { at: now(), raw, job });
      record(job);
      if (draft.callback) setTimeout(() => progress(job), 20).unref();
      return { job, deduplicated: false };
    },

    cancel(job) {
      if (ENDED.includes(job.status)) return false;
      job.cancelled = true;
      end(job, 'Cancelled', { summary: 'Cancelled' });
      return true;
    },

    summary: (job) => ({
      jobId: job.id, kind: job.draft.kind, title: job.draft.title, priority: job.draft.priority ?? 'normal',
      status: job.status, attemptCount: job.attempt, maxAttempts: job.draft.maxAttempts ?? 3,
      cancelRequested: job.cancelled, createdAt: at(job, 0), dependsOn: job.draft.dependsOn ?? [],
    }),

    detail(job) {
      const ran = job.status === 'Running' || ENDED.includes(job.status);
      return {
        jobId: job.id, draft: { ...job.draft, callback: undefined }, status: job.status, attemptCount: job.attempt,
        cancelRequested: job.cancelled, createdAt: at(job, 0),
        ...(ran ? { startedAt: at(job, 1500), nodeName: 'Test computer' } : {}),
        ...(ENDED.includes(job.status) ? { completedAt: at(job, 4000), result: job.result } : {}),
        ...(waits && job.status === 'Queued' ? { waiting: waits } : {}),
      };
    },
  };
}
