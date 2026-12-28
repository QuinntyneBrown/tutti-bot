import assert from 'node:assert/strict';
import { mkdtemp, readFile, rm } from 'node:fs/promises';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import test from 'node:test';
import { fileURLToPath } from 'node:url';
import { cleanEnv, run } from '../lib/process.mjs';
import { summarise } from '../lib/stats.mjs';
import { tuttiAddress } from '../lib/tutti-timing.mjs';
import { startTuttiDouble } from './doubles/tutti-double.mjs';

const script = fileURLToPath(new URL('../measure-thinking.mjs', import.meta.url));
const fake = fileURLToPath(new URL('./doubles/fake-agent.mjs', import.meta.url));
const fakes = { TUTTI_AGENT_CLAUDE_BIN: fake, TUTTI_AGENT_CODEX_BIN: fake, TUTTI_AGENT_AGY_BIN: fake };

const measure = (args, extra = {}) => run(process.execPath, [script, ...args], { env: cleanEnv(extra), timeoutMs: 60_000 });

test('the median is the middle run, and the worst the slowest', () => {
  assert.deepEqual(summarise([3, 1, 9]), { runs: 3, median: 3, worst: 9 });
  assert.deepEqual(summarise([4, 2]), { runs: 2, median: 3, worst: 4 });
  assert.deepEqual(summarise([]), { runs: 0, median: null, worst: null });
});

test('without a token it says what is missing and submits nothing', async () => {
  const done = await measure([]);
  assert.equal(done.code, 2);
  assert.match(done.stderr, /TUTTI_TOKEN is not set/);
  assert.match(done.stderr, /Clients & network/);
  assert.equal(done.stdout, '');
});

test('a token is never sent over plain HTTP to another computer', () => {
  assert.equal(tuttiAddress(undefined), 'https://tutti.local');
  assert.equal(tuttiAddress('http://127.0.0.1:7700/'), 'http://127.0.0.1:7700');
  assert.throws(() => tuttiAddress('http://192.168.1.20'), /must use https/);
});

test('through Tutti it reports the queue time from the job', async () => {
  const tutti = await startTuttiDouble({ times: { queued: 1500, run: 2500 } });
  const folder = await mkdtemp(join(tmpdir(), 'tutti-bot-test-'));
  try {
    const out = join(folder, 'results.json');
    const done = await measure(['--agents', 'codex', '--runs', '2', '--out', out],
      { TUTTI_URL: tutti.url, TUTTI_TOKEN: tutti.token });
    assert.equal(done.code, 0, done.stderr);
    assert.match(done.stdout, /\| codex \| job \| cold \| 2 \|.*\| 1\.5 \| 0 \|/);
    const report = JSON.parse(await readFile(out, 'utf8'));
    assert.equal(report.series.length, 2);
    assert.equal(report.series[0].results[0].agentRun, 2.5);

    const drafts = tutti.requests.filter((request) => request.method === 'POST');
    assert.equal(drafts.length, 5, 'two cold, one uncounted call and two warm');
    assert.equal(new Set(drafts.map((request) => request.headers['idempotency-key'])).size, 5);
    for (const { body } of drafts) {
      assert.equal(body.localOnly, true);
      assert.equal(body.maxAttempts, 1);
      assert.ok(body.timeLimitSeconds >= 60);
      assert.deepEqual(body.requiredCapabilities, ['agent:codex']);
    }
    assert.equal(new Set(drafts.slice(0, 2).map((request) => request.body.prompt)).size, 2, 'cold prompts differ');
    assert.equal(new Set(drafts.slice(2).map((request) => request.body.prompt)).size, 1, 'warm prompts are the same');
    assert.ok(!`${done.stdout}${done.stderr}${JSON.stringify(report)}`.includes(tutti.token));
  } finally {
    await tutti.close();
    await rm(folder, { recursive: true, force: true });
  }
});

test('a job no computer can take is cancelled, and the next agent still runs', async () => {
  const tutti = await startTuttiDouble({ waiting: { reason: 'agent-signed-out', message: 'claude is signed out.' } });
  try {
    const done = await measure(['--agents', 'claude,agy', '--runs', '2'], { TUTTI_URL: tutti.url, TUTTI_TOKEN: tutti.token });
    assert.equal(done.code, 1);
    assert.match(done.stderr, /claude is signed out/);
    assert.equal(tutti.jobs.size, 2, 'one job for each agent');
    assert.ok([...tutti.jobs.values()].every((job) => job.cancelled));
  } finally {
    await tutti.close();
  }
});

test('through Tutti a custom profile can be timed by its name', async () => {
  const tutti = await startTuttiDouble();
  try {
    const done = await measure(['--agents', 'tutti-bot-think', '--runs', '1'], { TUTTI_URL: tutti.url, TUTTI_TOKEN: tutti.token });
    assert.equal(done.code, 0, done.stderr);
    const draft = tutti.requests.find((request) => request.method === 'POST').body;
    assert.deepEqual(draft.requiredCapabilities, ['agent:tutti-bot-think']);
  } finally {
    await tutti.close();
  }
});

test('--cli times each CLI shape without a token', async () => {
  const done = await measure(['--cli', '--runs', '1'], fakes);
  assert.equal(done.code, 0, done.stderr);
  for (const agent of ['claude', 'codex', 'agy']) {
    for (const mode of ['tutti', 'lean', 'profile']) assert.match(done.stdout, new RegExp(`\\| ${agent} \\| ${mode} \\| warm \\| 1 \\|`));
  }
});

test('a signed-out CLI is recorded and does not stop the others', async () => {
  const done = await measure(['--cli', '--agents', 'claude,codex', '--mode', 'lean', '--runs', '3'],
    { ...fakes, FAKE_AGENT: 'signed-out' });
  assert.equal(done.code, 1);
  assert.match(done.stderr, /claude lean cold/);
  assert.match(done.stderr, /codex lean cold/);
  assert.doesNotMatch(done.stderr, /warm/);
  assert.match(done.stderr, /Not signed in/);
});
