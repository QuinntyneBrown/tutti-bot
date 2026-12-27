// Traces to: L2-064 (the embedding model runs locally; its files are checked before use)
import assert from 'node:assert/strict';
import { createHash } from 'node:crypto';
import { mkdtemp, readFile, readdir, rm, writeFile } from 'node:fs/promises';
import { createServer } from 'node:http';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { test } from 'node:test';
import { MODEL, fetchModel } from './fetch-model.mjs';

const sha256 = (text) => createHash('sha256').update(text).digest('hex');

async function setUp(t, served) {
  const requests = [];
  const server = createServer((request, response) => {
    requests.push(request.url);
    const body = served[request.url];
    response.writeHead(body === undefined ? 404 : 200).end(body);
  });
  await new Promise((resolve) => server.listen(0, '127.0.0.1', resolve));
  const folder = await mkdtemp(join(tmpdir(), 'tutti-bot-model-'));
  t.after(async () => {
    await new Promise((resolve) => server.close(resolve));
    await rm(folder, { recursive: true, force: true });
  });
  const model = {
    baseUrl: `http://127.0.0.1:${server.address().port}`,
    files: [{ name: 'vocab.txt', path: 'vocab.txt', size: 5, sha256: sha256('words') }],
  };
  return { folder, model, requests };
}

test('downloads a file that matches, and not again', async (t) => {
  const { folder, model, requests } = await setUp(t, { '/vocab.txt': 'words' });

  await fetchModel(folder, model);
  await fetchModel(folder, model);

  assert.equal(await readFile(join(folder, 'vocab.txt'), 'utf8'), 'words');
  assert.deepEqual(requests, ['/vocab.txt']);
});

test('replaces a damaged file', async (t) => {
  const { folder, model } = await setUp(t, { '/vocab.txt': 'words' });
  await writeFile(join(folder, 'vocab.txt'), 'w0rds');

  await fetchModel(folder, model);

  assert.equal(await readFile(join(folder, 'vocab.txt'), 'utf8'), 'words');
});

test('keeps nothing that does not match its checksum, is too long or is missing', async (t) => {
  for (const [served, expected] of [
    [{ '/vocab.txt': 'other' }, /checksum/],
    [{ '/vocab.txt': 'words and more' }, /longer/],
    [{}, /404/],
  ]) {
    const { folder, model } = await setUp(t, served);

    await assert.rejects(fetchModel(folder, model), expected);

    assert.deepEqual(await readdir(folder), []);
  }
});

test('pins the model of ADR 0020 to one revision', () => {
  assert.match(MODEL.baseUrl, /all-MiniLM-L6-v2\/resolve\/1110a243fdf4706b3f48f1d95db1a4f5529b4d41$/);
  assert.deepEqual(MODEL.files.map((file) => file.name), ['model.onnx', 'vocab.txt']);
});
