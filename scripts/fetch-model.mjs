// Downloads the embedding model of docs/adr/0020 (all-MiniLM-L6-v2, Apache-2.0) and checks every file against
// its SHA-256 before it takes its name. The model is 90 MB and is never committed.
//
//   node scripts/fetch-model.mjs [folder]     default: models/all-MiniLM-L6-v2
import { createHash, randomBytes } from 'node:crypto';
import { createReadStream } from 'node:fs';
import { mkdir, open, rename, rm, stat } from 'node:fs/promises';
import { join } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';

export const MODEL = {
  baseUrl:
    'https://huggingface.co/sentence-transformers/all-MiniLM-L6-v2/resolve/1110a243fdf4706b3f48f1d95db1a4f5529b4d41',
  files: [
    {
      name: 'model.onnx',
      path: 'onnx/model.onnx',
      size: 90_405_214,
      sha256: '6fd5d72fe4589f189f8ebc006442dbb529bb7ce38f8082112682524616046452',
    },
    {
      name: 'vocab.txt',
      path: 'vocab.txt',
      size: 231_508,
      sha256: '07eced375cec144d27c900241f3e339478dec958f92fddbc551f295c992038a3',
    },
  ],
};

async function matches(path, file) {
  const found = await stat(path).catch(() => null);
  if (found?.size !== file.size) return false;
  const hash = createHash('sha256');
  for await (const chunk of createReadStream(path)) hash.update(chunk);
  return hash.digest('hex') === file.sha256;
}

async function download(url, path, file) {
  const response = await fetch(url, { signal: AbortSignal.timeout(15 * 60_000) });
  if (!response.ok) throw new Error(`${url} answered ${response.status}.`);
  const partial = `${path}.${randomBytes(4).toString('hex')}.partial`;
  const hash = createHash('sha256');
  const handle = await open(partial, 'wx');
  try {
    let length = 0;
    for await (const chunk of response.body) {
      length += chunk.length;
      if (length > file.size) throw new Error(`${url} sent a file longer than the ${file.size} bytes expected.`);
      hash.update(chunk);
      await handle.write(chunk);
    }
    if (hash.digest('hex') !== file.sha256) throw new Error(`${url} does not have the pinned checksum.`);
    await handle.close();
    await rename(partial, path);
  } finally {
    await handle.close();
    await rm(partial, { force: true });
  }
}

/** Makes the folder hold exactly the pinned files. */
export async function fetchModel(folder, model = MODEL, log = () => {}) {
  await mkdir(folder, { recursive: true });
  for (const file of model.files) {
    const path = join(folder, file.name);
    if (await matches(path, file)) {
      log(`${file.name} is already there.`);
      continue;
    }
    log(`Downloading ${file.name} (${Math.ceil(file.size / 1_000_000)} MB)…`);
    await download(`${model.baseUrl}/${file.path}`, path, file);
    log(`${file.name} is verified.`);
  }
}

if (import.meta.url === pathToFileURL(process.argv[1] ?? '').href) {
  const folder = process.argv[2] ?? fileURLToPath(new URL('../models/all-MiniLM-L6-v2', import.meta.url));
  try {
    await fetchModel(folder, MODEL, console.log);
  } catch (error) {
    console.error(error.message);
    process.exit(1);
  }
}
