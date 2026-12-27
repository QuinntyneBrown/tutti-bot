// Builds the release packages of docs/detailed-designs/platform/install-and-start.
//
//   npm run fetch:model
//   npm run package -- [--dry-run] [--out folder] [--model folder] [platform…]     default: every platform
import { execFileSync } from 'node:child_process';
import { createHash } from 'node:crypto';
import { createReadStream, existsSync } from 'node:fs';
import { cp, mkdir, readdir, rename, rm, stat, writeFile } from 'node:fs/promises';
import { join, relative, resolve, sep } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { parseArgs } from 'node:util';
import { MODEL } from './fetch-model.mjs';

export const PLATFORMS = ['win-x64', 'win-arm64', 'osx-arm64', 'osx-x64'];

const ROOT = fileURLToPath(new URL('..', import.meta.url));

// npm is a .cmd file on Windows, which only a shell starts. No argument to it holds a path or a space.
// COPYFILE_DISABLE keeps macOS tar from adding AppleDouble files to an archive.
function execute(command, args, cwd) {
  const shell = command === 'npm' && process.platform === 'win32';
  execFileSync(command, args, { cwd, stdio: 'inherit', shell, env: { ...process.env, COPYFILE_DISABLE: '1' } });
}

async function sha256(path) {
  const hash = createHash('sha256');
  for await (const chunk of createReadStream(path)) hash.update(chunk);
  return hash.digest('hex');
}

async function checkModel(folder, model) {
  for (const file of model.files) {
    const path = join(folder, file.name);
    const found = await stat(path).catch(() => null);
    if (!found) throw new Error(`${file.name} is missing from ${folder}. Run npm run fetch:model.`);
    if (found.size !== file.size || (await sha256(path)) !== file.sha256) {
      throw new Error(`${file.name} in ${folder} does not have the pinned checksum. Run npm run fetch:model.`);
    }
  }
}

async function writeManifest(folder, platform) {
  const files = [];
  for (const entry of await readdir(folder, { recursive: true, withFileTypes: true })) {
    if (entry.isDirectory()) continue;
    const path = join(entry.parentPath, entry.name);
    if (!entry.isFile()) throw new Error(`${path} is not a plain file.`);
    files.push({ path: relative(folder, path).split(sep).join('/'), sha256: await sha256(path) });
  }
  files.sort((a, b) => (a.path < b.path ? -1 : 1));
  await writeFile(join(folder, 'manifest.json'), `${JSON.stringify({ platform, files }, null, 2)}\n`);
}

function hostName(platform) {
  return platform.startsWith('win-') ? 'TuttiBot.Host.exe' : 'TuttiBot.Host';
}

function contents(platform, model) {
  return [`host ${hostName(platform)}`, 'UI wwwroot/', 'sidecar sidecar/sidecar.js',
    ...model.files.map((file) => `model model/${file.name}`), 'manifest manifest.json'];
}

async function build(folder, platform, { root, modelFolder, model, run }) {
  const [system, processor] = platform.split('-');
  await run('dotnet', ['publish', 'src/TuttiBot.Host', '-c', 'Release', '-r', platform, '--self-contained', 'true',
    '-p:RestoreLockedMode=true', '-o', folder], root);

  await cp(join(root, 'src/tutti-bot-web/dist/app/browser'), join(folder, 'wwwroot'), { recursive: true });

  const source = join(root, 'src/whatsapp-sidecar');
  const sidecar = join(folder, 'sidecar');
  await cp(join(source, 'dist'), sidecar, { recursive: true });
  for (const name of ['package.json', 'package-lock.json']) await cp(join(source, name), join(sidecar, name));
  await run('npm', ['ci', '--omit=dev', '--ignore-scripts', '--no-bin-links',
    `--os=${system === 'win' ? 'win32' : 'darwin'}`, `--cpu=${processor}`], sidecar);

  await mkdir(join(folder, 'model'));
  for (const file of model.files) await cp(join(modelFolder, file.name), join(folder, 'model', file.name));

  const installer = join(root, 'installer', system === 'win' ? 'windows' : 'macos');
  if (existsSync(installer)) await cp(installer, join(folder, 'installer'), { recursive: true });
}

/** The archive and its digest take their names only when both are complete. */
async function archivePackage(out, name, run) {
  const archive = `${name}.tar.gz`;
  const files = [archive, `${archive}.sha256`];
  const [partial, partialDigest] = files.map((file) => `${file}.partial`);
  try {
    // Relative names: some tar programs read a drive letter as a remote host.
    await run('tar', ['-czf', partial, name], out);
    await writeFile(join(out, partialDigest), `${await sha256(join(out, partial))}  ${archive}\n`);
    for (const file of files) await rename(join(out, `${file}.partial`), join(out, file));
  } finally {
    for (const file of files) await rm(join(out, `${file}.partial`), { force: true });
  }
}

/** Builds each platform beside its old package, which is replaced only when the new one is complete. */
export async function packageRelease({
  platforms = PLATFORMS,
  out = join(ROOT, 'dist/packages'),
  modelFolder = join(ROOT, 'models/all-MiniLM-L6-v2'),
  model = MODEL,
  root = ROOT,
  run = execute,
  log = () => {},
} = {}) {
  await checkModel(modelFolder, model);
  await run('npm', ['run', 'build'], join(root, 'src/tutti-bot-web'));
  await run('npm', ['run', 'build'], join(root, 'src/whatsapp-sidecar'));

  for (const platform of platforms) {
    const name = `tutti-bot-${platform}`;
    const target = resolve(out, name);
    const staging = `${target}.partial`;
    await rm(staging, { recursive: true, force: true });
    await mkdir(staging, { recursive: true });
    try {
      await build(staging, platform, { root, modelFolder, model, run });
      await writeManifest(staging, platform);
      await rm(target, { recursive: true, force: true });
      await rename(staging, target);
    } finally {
      await rm(staging, { recursive: true, force: true });
    }

    await archivePackage(out, name, run);
    log(`${target} and ${name}.tar.gz are built.`);
  }
}

if (import.meta.url === pathToFileURL(process.argv[1] ?? '').href) {
  try {
    const { values, positionals } = parseArgs({
      allowPositionals: true,
      options: { 'dry-run': { type: 'boolean' }, out: { type: 'string' }, model: { type: 'string' } },
    });
    const unknown = positionals.find((platform) => !PLATFORMS.includes(platform));
    if (unknown) throw new Error(`Unknown platform ${unknown}. Use ${PLATFORMS.join(', ')}.`);
    const platforms = positionals.length ? positionals : PLATFORMS;
    const out = resolve(values.out ?? join(ROOT, 'dist/packages'));
    if (values['dry-run']) {
      for (const platform of platforms) {
        console.log(`tutti-bot-${platform} -> ${join(out, `tutti-bot-${platform}`)}`);
        for (const line of contents(platform, MODEL)) console.log(`  ${line}`);
      }
    } else {
      await packageRelease({ platforms, out, modelFolder: values.model && resolve(values.model), log: console.log });
    }
  } catch (error) {
    console.error(error.message);
    process.exit(1);
  }
}
