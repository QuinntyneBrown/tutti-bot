// The queries of GET /api/jobs. Answers null when a value is not a documented one.
import { ENDED } from './job-views.mjs';

const STATUSES = ['active', 'done', 'blocked', 'queued', 'running', 'succeeded', 'failed', 'cancelled'];
const whole = (text, min, max) => (/^\d+$/.test(text) && Number(text) >= min && Number(text) <= max ? Number(text) : null);

export function listJobs(jobs, query, now, summary) {
  const { status, kind, q, within, place, limit = '50', cursor = '0' } = Object.fromEntries(query);
  const size = whole(limit, 1, 200);
  const from = whole(cursor, 0, jobs.size);
  if (size === null || from === null || (status && !STATUSES.includes(status))) return null;
  if ((within && whole(within, 1, 525_600) === null) || (place && !['others', 'local-only'].includes(place))) return null;
  const ended = (job) => ENDED.includes(job.status);
  const found = [...jobs.values()].reverse().filter((job) =>
    (!status || (status === 'active' ? !ended(job) : status === 'done' ? ended(job) : job.status.toLowerCase() === status))
    && (!kind || job.draft.kind === kind)
    && (!q || job.draft.title.toLowerCase().includes(q.toLowerCase()))
    && (!within || (ended(job) && now - job.created <= Number(within) * 60_000))
    && (!place || (place === 'local-only' ? job.draft.localOnly === true : false)));
  const next = from + size;
  return { items: found.slice(from, next).map(summary), total: found.length, ...(next < found.length ? { nextCursor: `${next}` } : {}) };
}
