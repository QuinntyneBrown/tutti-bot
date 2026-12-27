// Times the same decision as a Tutti job, using only the documented client API.
import { randomUUID } from 'node:crypto';
import { nonce, PROMPT, readDecision, SCHEMA } from './decision.mjs';

const ENDED = ['Succeeded', 'Failed', 'Cancelled'];
const sleep = (ms) => new Promise((resolve) => setTimeout(resolve, ms));

export function tuttiAddress(value) {
  const url = new URL(value || 'https://tutti.local');
  const loopback = ['localhost', '127.0.0.1', '[::1]'].includes(url.hostname);
  if (url.protocol !== 'https:' && !(url.protocol === 'http:' && loopback)) {
    throw new Error('TUTTI_URL must use https, or http on this computer. The token is not sent elsewhere.');
  }
  return url.origin;
}

export function tuttiClient(address, token) {
  return async function api(path, { method = 'GET', body, headers = {} } = {}) {
    const response = await fetch(address + path, {
      method,
      redirect: 'error',
      headers: { Authorization: `Bearer ${token}`, ...(body ? { 'Content-Type': 'application/json' } : {}), ...headers },
      body: body ? JSON.stringify(body) : undefined,
      signal: AbortSignal.timeout(30_000),
    });
    const text = await response.text();
    if (!response.ok) throw new Error(`Tutti answered ${response.status}: ${text.slice(0, 200)}`);
    return text ? JSON.parse(text) : null;
  };
}

const between = (from, to) => (from && to ? (Date.parse(to) - Date.parse(from)) / 1000 : null);

export async function timeJob(api, agent, { cold, timeoutMs, pollMs = 100 }) {
  const started = performance.now();
  const sent = await api('/api/jobs', {
    method: 'POST',
    headers: { 'Idempotency-Key': `measure-thinking-${randomUUID()}` },
    body: {
      kind: 'custom',
      title: `Measure thinking delay (${agent})`,
      prompt: (cold ? `${nonce()}\n` : '') + PROMPT,
      requiredCapabilities: [`agent:${agent}`],
      localOnly: true,
      maxAttempts: 1,
      timeLimitSeconds: Math.max(60, Math.ceil(timeoutMs / 1000)),
      output: { format: 'json', schema: SCHEMA },
    },
  });
  const path = `/api/jobs/${encodeURIComponent(sent.jobId)}`;
  let job;
  try {
    do {
      await sleep(pollMs);
      job = await api(path);
      const seconds = (performance.now() - started) / 1000;
      if (ENDED.includes(job.status)) break;
      if (job.waiting && job.waiting.reason !== 'all-busy') return await giveUp(job.waiting.message);
      if (seconds * 1000 > timeoutMs) return await giveUp(`still ${job.status} after ${Math.round(seconds)} s`);
    } while (true);
  } catch (error) {
    await api(`${path}/cancel`, { method: 'POST' }).catch(() => {});
    throw error;
  }
  const answer = readDecision(job.result?.output);
  const ok = job.status === 'Succeeded' && answer !== null;
  return {
    ok,
    seconds: (performance.now() - started) / 1000,
    queue: between(job.createdAt, job.startedAt),
    agentRun: between(job.startedAt, job.completedAt),
    action: answer?.action,
    error: ok ? undefined : (job.result?.summary ?? job.status),
  };

  async function giveUp(reason) {
    await api(`${path}/cancel`, { method: 'POST' });
    return { ok: false, seconds: (performance.now() - started) / 1000, error: reason, stop: true };
  }
}
