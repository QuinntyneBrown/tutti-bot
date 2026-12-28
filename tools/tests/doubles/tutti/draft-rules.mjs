// The job draft of Tutti's client API: its fields and their limits. Any other field is refused.
const KINDS = ['spec', 'design', 'implement', 'test', 'review', 'custom'];
const LOCAL_HOST = /^(localhost|\[::1\]|127\.\d+\.\d+\.\d+|10\.\d+\.\d+\.\d+|192\.168\.\d+\.\d+|172\.(1[6-9]|2\d|3[01])\.\d+\.\d+|.+\.local)$/;
const REPOSITORY = /^(https:\/\/|ssh:\/\/|git@)/;

const text = (max) => (value) => typeof value === 'string' && value.length >= 1 && value.length <= max;
const within = (min, max) => (value) => Number.isInteger(value) && value >= min && value <= max;
const oneOf = (...values) => (value) => values.includes(value);
const flag = (value) => typeof value === 'boolean';
const list = (max, item) => (value) => Array.isArray(value) && value.length <= max && value.every(item);
const object = (fields, required) => (value) => value !== null && typeof value === 'object'
  && required.every((name) => name in value) && Object.entries(value).every(([name, item]) => fields[name]?.(item));

const FIELDS = {
  kind: oneOf(...KINDS),
  title: text(200),
  prompt: text(65_536),
  repository: object({ url: (v) => text(2048)(v) && REPOSITORY.test(v), ref: text(255) }, ['url']),
  requiredCapabilities: list(16, (v) => /^[a-z0-9:._-]{1,64}$/.test(v)),
  priority: oneOf('low', 'normal', 'high'),
  dependsOn: list(32, (v) => /^[0-9a-f-]{36}$/i.test(v)),
  dedupKey: text(128),
  maxAttempts: within(1, 5),
  localOnly: flag,
  pushBranch: flag,
  timeLimitSeconds: within(60, 14_400),
  output: object({ format: oneOf('text', 'json'), schema: (v) => v !== null && typeof v === 'object' && JSON.stringify(v).length <= 65_536 }, []),
  callback: object({ url: text(2048), secret: (v) => text(256)(v) && v.length >= 16 }, ['url', 'secret']),
};

/** The problem details of a draft Tutti refuses, or null. `find` gives the client's job of an ID. */
export function refusal(draft, find) {
  const problem = (extra) => ({ title: 'The job draft is not valid', ...extra });
  if (draft === null || typeof draft !== 'object' || Array.isArray(draft)) return problem({ detail: 'The body is not a job draft.' });
  const errors = {};
  for (const name of ['kind', 'title', 'prompt']) if (!(name in draft)) errors[name] = ['Required.'];
  for (const [name, value] of Object.entries(draft)) {
    if (!Object.hasOwn(FIELDS, name)) errors[name] = ['Unknown field.'];
    else if (!FIELDS[name](value)) errors[name] = ['Not valid.'];
  }
  if (Object.keys(errors).length) return problem({ errors });
  if (draft.callback && !(URL.canParse(draft.callback.url) && LOCAL_HOST.test(new URL(draft.callback.url).hostname))) {
    return problem({ code: 'callback-url-not-local' });
  }
  const needed = (draft.dependsOn ?? []).map(find);
  if (needed.includes(undefined)) return problem({ code: 'unknown-dependency' });
  if (!draft.localOnly && needed.some((job) => job.draft.localOnly)) {
    return problem({ errors: { dependsOn: ['A factory job cannot depend on a local job.'] } });
  }
  return null;
}
