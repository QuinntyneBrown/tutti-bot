import { startTuttiDouble } from '../tests/doubles/tutti-double.mjs';

const double = await startTuttiDouble();
try {
  const request = async (path, draft) => {
    const response = await fetch(double.url + path, {
      method: draft ? 'POST' : 'GET',
      headers: { Authorization: 'Bearer ' + double.token, 'Content-Type': 'application/json' },
      body: JSON.stringify(draft),
    });
    if (!response.ok) throw Error(String(response.status));
    return response.json();
  };
  const rows = [];
  for (const title of process.argv.slice(2)) {
    const job = await request('/api/jobs', { kind: 'custom', title, prompt: 'Synthetic demonstration' });
    const result = await request('/api/jobs/' + job.jobId);
    rows.push({ title, status: result.status });
  }
  console.log(JSON.stringify(rows));
} finally {
  await double.close();
}
