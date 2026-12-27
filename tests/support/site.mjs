// A temporary copy of the repository's viewer over synthetic issues.
import { cp, mkdir, mkdtemp, rm, writeFile } from 'node:fs/promises';
import os from 'node:os';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { createServer } from '../../tools/issues-viewer/server.mjs';

export const repoRoot = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..', '..');

/**
 * Serve `files` (repository-relative path -> text) on a free loopback port.
 * `close()` stops the server and deletes the temporary folder.
 */
export async function serveSite(files = {}) {
  const root = await mkdtemp(path.join(os.tmpdir(), 'tutti-bot-issues-'));
  for (const shared of ['tools/issues-viewer', 'docs/design-system', 'docs/issues/README.md', 'docs/issues/TEMPLATE.md']) {
    await cp(path.join(repoRoot, shared), path.join(root, shared), { recursive: true });
  }
  for (const [name, text] of Object.entries(files)) {
    await mkdir(path.dirname(path.join(root, name)), { recursive: true });
    await writeFile(path.join(root, name), text);
  }
  const server = createServer(root);
  await new Promise((resolve) => server.listen(0, '127.0.0.1', resolve));
  return {
    root,
    url: `http://127.0.0.1:${server.address().port}/`,
    async close() {
      server.closeAllConnections();
      await new Promise((resolve) => server.close(resolve));
      await rm(root, { recursive: true, force: true });
    },
  };
}
