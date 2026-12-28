// A job of the double as each documented answer shows it. A callback's secret is never shown.
export const ENDED = ['Succeeded', 'Failed', 'Cancelled'];
const NODE = '11111111-1111-4111-8111-111111111111';
const NODE_NAME = 'Test computer';

export function jobViews({ client, waiting }) {
  const at = (time) => new Date(time).toISOString();
  const sender = { ...client, kind: 'cli' };
  const ended = (job) => ENDED.includes(job.status);
  const times = (job) => ({
    createdAt: at(job.created),
    ...(job.attempt ? { node: NODE, startedAt: at(job.started) } : {}),
    ...(ended(job) ? { completedAt: at(job.completed) } : {}),
    ...(job.status === 'Cancelled' ? { reason: 'cancelled', cancelledBy: sender } : {}),
    ...(waiting() && job.status === 'Queued' ? { waiting: waiting() } : {}),
  });

  return {
    summary: ({ draft, ...job }) => ({
      jobId: job.id, kind: draft.kind, title: draft.title, priority: draft.priority ?? 'normal', status: job.status,
      attemptCount: job.attempt, maxAttempts: draft.maxAttempts ?? 3, cancelRequested: job.cancelled,
      dependsOn: draft.dependsOn ?? [], client: sender, ...(draft.localOnly ? { localOnly: true } : {}), ...times(job),
    }),

    detail({ draft: { callback, ...draft }, ...job }) {
      return {
        jobId: job.id,
        draft: { requiredCapabilities: [], priority: 'normal', dependsOn: [], maxAttempts: 3, pushBranch: false, ...draft },
        status: job.status, createdBy: NODE, client: sender, attemptCount: job.attempt, cancelRequested: job.cancelled,
        createdTimestamp: job.created, updatedTimestamp: job.created + job.events.length, ...times(job),
        ...(job.attempt ? { nodeName: NODE_NAME } : {}),
        ...(job.key ? { idempotencyKey: job.key } : {}),
        ...(callback ? { callback: { url: callback.url, state: job.called ?? 'waiting', attempts: [], maxAttempts: 5 } } : {}),
        ...(ended(job) ? { result: job.result } : {}),
      };
    },

    history: (job) => [
      ['JobCreated', job.created], ...(job.attempt ? [['JobStarted', job.started]] : []),
      ...(ended(job) ? [[job.status === 'Cancelled' ? 'JobCancelled' : 'JobCompleted', job.completed]] : []),
    ].map(([type, time], sequence) => ({
      type, jobId: job.id, origin: NODE, sequence, timestamp: time, at: at(time),
    })),

    lines: (job) => job.lines.map((text, i) => ({ at: at((job.started ?? job.created) + i), text })),
  };
}
