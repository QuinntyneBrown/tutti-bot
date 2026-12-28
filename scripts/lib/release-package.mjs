// A synthetic unpacked release package, for the tests of the installers.
import { createHash } from 'node:crypto';
import { cp, mkdir, readFile, readdir, writeFile } from 'node:fs/promises';
import { dirname, join, sep } from 'node:path';

export async function write(path, text) {
  await mkdir(dirname(path), { recursive: true });
  await writeFile(path, text);
}

/** Writes the manifest as scripts/package.mjs does. */
export async function seal(folder, platform) {
  const files = [];
  for (const entry of await readdir(folder, { recursive: true, withFileTypes: true })) {
    const path = join(entry.parentPath, entry.name);
    if (entry.isDirectory() || entry.name === 'manifest.json') continue;
    files.push({
      path: path.slice(folder.length + 1).split(sep).join('/'),
      sha256: createHash('sha256').update(await readFile(path)).digest('hex'),
    });
  }
  await writeFile(join(folder, 'manifest.json'), JSON.stringify({ platform, files }));
}

export async function releasePackage(folder, platform, installer, host) {
  await cp(installer, join(folder, 'installer'), { recursive: true });
  await write(join(folder, host), 'host');
  await write(join(folder, 'sidecar/sidecar.js'), 'sidecar');
  await seal(folder, platform);
}

/** Every path in a folder, to see that nothing changed. */
export const everything = async (folder) => (await readdir(folder, { recursive: true })).sort();
