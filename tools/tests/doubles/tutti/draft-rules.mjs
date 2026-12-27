// The job draft of Tutti's client API: its fields and their limits. Any other field is refused.
const FIELDS = ['kind', 'title', 'prompt', 'repository', 'requiredCapabilities', 'priority', 'dependsOn', 'dedupKey',
  'maxAttempts', 'localOnly', 'pushBranch', 'timeLimitSeconds', 'output', 'callback'];
const KINDS = ['spec', 'design', 'implement', 'test', 'review', 'custom'];
const LOCAL_HOST = /^(localhost|\[::1\]|127\.\d+\.\d+\.\d+|10\.\d+\.\d+\.\d+|192\.168\.\d+\.\d+|172\.(1[6-9]|2\d|3[01])\.\d+\.\d+|.+\.local)$/;

const within = (value, min, max) => value === undefined || (Number.isInteger(value) && value >= min && value <= max);
const text = (value, max) => typeof value === 'string' && value.length >= 1 && value.length <= max;

export function refusal(draft) {
  if (!draft || Object.keys(draft).some((field) => !FIELDS.includes(field))) return 'The job draft is not valid';
  if (!KINDS.includes(draft.kind) || !text(draft.title, 200) || !text(draft.prompt, 65_536)) return 'The job draft is not valid';
  if (!within(draft.timeLimitSeconds, 60, 14_400) || !within(draft.maxAttempts, 1, 5)) return 'The job draft is not valid';
  if ((draft.requiredCapabilities?.length ?? 0) > 16 || (draft.dependsOn?.length ?? 0) > 32) return 'The job draft is not valid';
  if (draft.dedupKey !== undefined && !text(draft.dedupKey, 128)) return 'The job draft is not valid';
  if (draft.callback) {
    const { url, secret } = draft.callback;
    if (!URL.canParse(url) || !LOCAL_HOST.test(new URL(url).hostname)) return 'The callback address is not local';
    if (typeof secret !== 'string' || secret.length < 16 || secret.length > 256) return 'The job draft is not valid';
  }
  return null;
}
