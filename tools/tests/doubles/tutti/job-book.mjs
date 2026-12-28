// The double's jobs: idempotency keys, statuses, waiting reasons and the events of each job.
import { randomUUID } from 'node:crypto';
import { sendCallback } from './callbacks.mjs';
import { ENDED, jobViews } from './job-views.mjs';

const KEY_PERIOD_MS = 24 * 3600 * 1000;

export function jobBook({ agent, waiting, client, times }) {
  // `times` ({ queued, run }, in ms) are the lengths each job reports instead of the real ones.
  const jobs = new Map();
  const keys = new Map();
  // The part of a title whose jobs do not end; every title holds the empty text.
  let held = null;
  let waits = waiting ?? null;
  let offset = 0;
  let sequence = 0;
  const now = () => Date.now() + offset;
  const views = jobViews({ client, waiting: () => waits });

  function publish(job, type, data) {
    sequence += 1;
    const event = { id: `e-${sequence}`, type, data };
    job.events.push(event);
    for (const listener of job.listeners) listener(event);
  }

  function record(job) {
    const data = { jobId: job.id, status: job.status, attempt: job.attempt };
    if (waits && job.status === 'Queued') data.waiting = waits;
    if (ENDED.includes(job.status) && job.result) data.result = job.result;
    publish(job, 'status', data);
  }

  function say(job, line) {
    job.lines.push(line);
    publish(job, 'output', { line, at: new Date(now()).toISOString() });
  }

  function end(job, status, result) {
    job.status = status;
    job.completed = times ? job.started + times.run : now();
    job.result = result;
    record(job);
    if (job.draft.callback) void sendCallback(job, new Date(now()).toISOString()).then((sent) => { job.called = sent ? 'sent' : 'failed'; });
    for (const next of jobs.values()) if (next.listeners.size || next.draft.callback) progress(next);
  }

  /** A computer takes a queued job, and it ends with the scripted answer unless it is held. */
  function progress(job) {
    if (ENDED.includes(job.status)) return job;
    if (job.cancelled) {
      end(job, 'Cancelled', { summary: 'Cancelled' });
      return job;
    }
    if (job.status === 'Blocked') {
      if (!job.draft.dependsOn.every((id) => progress(jobs.get(id)).status === 'Succeeded')) return job;
      job.status = 'Queued';
      record(job);
    }
    if (waits) return job;
    if (job.status === 'Queued') {
      job.status = 'Running';
      job.attempt = 1;
      job.started = times ? job.created + times.queued : now();
      record(job);
    }
    if (held === null || !job.draft.title.includes(held)) {
      const { output, status = 'Succeeded', summary = 'Scripted answer' } = job.answer;
      say(job, summary);
      end(job, status, { summary, exitCode: status === 'Succeeded' ? 0 : 1, ...(output === undefined ? {} : { output }) });
    }
    return job;
  }

  /** Tutti works on by itself; the double does so for each job that someone follows. */
  function progressAll() {
    for (const job of jobs.values()) if (job.draft.callback || job.listeners.size) progress(job);
  }

  return {
    jobs,
    progress,
    script: (answers) => agent.script(answers),
    hold: (title = '') => { held = title; },
    release() {
      held = null;
      progressAll();
    },
    /** A stream tells each new reason, and that a computer took the job when there is none. */
    wait(reason) {
      waits = reason;
      for (const job of jobs.values()) if (reason && job.status === 'Queued' && job.listeners.size) record(job);
      progressAll();
    },
    waiting: () => waits,
    advance: (seconds) => { offset += seconds * 1000; },
    /** Prints a line of a running job. */
    say: (id, line) => say(jobs.get(id), line),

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
        id: randomUUID(), draft, key, status: draft.dependsOn?.length ? 'Blocked' : 'Queued', attempt: 0, created: now(),
        cancelled: false, answer: agent.answer(draft), result: undefined, lines: [], events: [], listeners: new Set(),
      };
      jobs.set(job.id, job);
      if (key) keys.set(key, { at: now(), raw, job });
      record(job);
      if (draft.callback) setTimeout(() => progress(job), 20).unref();
      return { job, deduplicated: false };
    },

    /** A job that no computer holds ends at once; a running one when its agent has stopped, by the next look at it. */
    cancel(job) {
      if (ENDED.includes(job.status)) return false;
      job.cancelled = true;
      if (job.status !== 'Running') progress(job);
      else setTimeout(() => progress(job), 20).unref();
      return true;
    },

    now,
    ...views,
  };
}
