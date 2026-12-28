// Posts Tutti's signed callback when a job ends, with the documented retries shortened for tests. Says whether it arrived.
import { createHmac, randomUUID } from 'node:crypto';

export async function sendCallback(job, occurredAt, { delays = [30, 60, 120, 240] } = {}) {
  const { url, secret } = job.draft.callback;
  const body = JSON.stringify({ type: `job.${job.status.toLowerCase()}`, jobId: job.id, status: job.status, result: job.result, occurredAt });
  const delivery = randomUUID();
  for (let attempt = 0; attempt <= delays.length; attempt += 1) {
    const t = Math.floor(Date.parse(occurredAt) / 1000);
    const signature = createHmac('sha256', secret).update(`${t}.${body}`).digest('hex');
    try {
      const response = await fetch(url, {
        method: 'POST',
        redirect: 'error',
        headers: { 'Content-Type': 'application/json', 'Tutti-Delivery': delivery, 'Tutti-Signature': `t=${t},v1=${signature}` },
        body,
        signal: AbortSignal.timeout(10_000),
      });
      if (response.ok || response.status === 410) return response.ok;
    } catch {
      // Not reachable: try again.
    }
    if (attempt < delays.length) await new Promise((resolve) => setTimeout(resolve, delays[attempt]).unref());
  }
  return false;
}
