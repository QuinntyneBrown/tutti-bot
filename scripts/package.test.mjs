import assert from 'node:assert/strict';
import { execFileSync } from 'node:child_process';
import { createHash } from 'node:crypto';
import { mkdir, mkdtemp, readFile, readdir, rm, stat, writeFile } from 'node:fs/promises';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';

const script = fileURLToPath(new URL('./package.mjs', import.meta.url));
const sha256 = (data) => createHash('sha256').update(data).digest('hex');
const model = { files: [{ name: 'model.onnx', size: 5, sha256: sha256('words') }] };

async function temporary(t) {
  const folder = await mkdtemp(join(tmpdir(), 'tutti-bot-package-'));
  t.after(() => rm(folder, { recursive: true, force: true }));
  return folder;
}

async function write(path, text) {
  await mkdir(dirname(path), { recursive: true });
  await writeFile(path, text);
}

/** A repository of synthetic files, and stand-ins for the dotnet and npm commands. */
async function setUp(t) {
  const folder = await temporary(t);
  const root = join(folder, 'repository');
  const sidecar = join(root, 'src/whatsapp-sidecar');
  await write(join(sidecar, 'package.json'), '{"type":"module"}');
  await write(join(sidecar, 'package-lock.json'), '{}');
  await write(join(root, 'installer/macos/install.sh'), 'install');
  await write(join(folder, 'model/model.onnx'), 'words');
  const commands = [];
  const run = async (command, args, cwd) => {
    commands.push([command, ...args].join(' '));
    if (command === 'tar') execFileSync('tar', args, { cwd });
    else if (command === 'dotnet') await write(join(args[args.indexOf('-o') + 1], 'TuttiBot.Host'), 'host');
    else if (args[0] === 'ci') await write(join(cwd, 'node_modules/baileys/index.js'), 'baileys');
    else if (cwd === sidecar) await write(join(sidecar, 'dist/sidecar.js'), 'sidecar');
    else await write(join(cwd, 'dist/app/browser/index.html'), 'page');
  };
  const options = { platforms: ['osx-arm64'], out: join(folder, 'out'), modelFolder: join(folder, 'model'), model, root, run };
  return { folder, options, commands, built: join(folder, 'out/tutti-bot-osx-arm64') };
}

// Traces to: L2-073
test('a dry run lists the host, UI, sidecar, model and manifest for each platform', async (t) => {
  const out = join(await temporary(t), 'out');

  const listed = execFileSync(process.execPath, [script, '--dry-run', '--out', out], { encoding: 'utf8' });

  for (const [platform, host] of [['win-x64', 'TuttiBot.Host.exe'], ['win-arm64', 'TuttiBot.Host.exe'],
    ['osx-arm64', 'TuttiBot.Host'], ['osx-x64', 'TuttiBot.Host']]) {
    const part = listed.split(/^(?=tutti-bot-)/m).find((text) => text.startsWith(`tutti-bot-${platform} `));
    for (const line of [`host ${host}`, 'UI wwwroot/', 'sidecar sidecar/sidecar.js', 'model model/model.onnx',
      'model model/vocab.txt', 'manifest manifest.json']) {
      assert.ok(part?.includes(`  ${line}\n`), `${platform} does not list ${line}:\n${listed}`);
    }
  }
  await assert.rejects(stat(out), { code: 'ENOENT' });
});

// Traces to: L2-073
test('a package holds one host with its UI, one sidecar, the model and a digest of each file', async (t) => {
  const { options, commands, built, folder } = await setUp(t);
  const { packageRelease } = await import('./package.mjs');

  await packageRelease(options);

  const { platform, files } = JSON.parse(await readFile(join(built, 'manifest.json'), 'utf8'));
  assert.equal(platform, 'osx-arm64');
  assert.deepEqual(files.map((file) => file.path), ['TuttiBot.Host', 'installer/install.sh', 'model/model.onnx',
    'sidecar/node_modules/baileys/index.js', 'sidecar/package-lock.json', 'sidecar/package.json',
    'sidecar/sidecar.js', 'wwwroot/index.html']);
  for (const file of files) assert.equal(file.sha256, sha256(await readFile(join(built, file.path))), file.path);
  assert.ok(commands.some((line) => line.includes('publish') && line.includes('-r osx-arm64 --self-contained true')));
  assert.ok(commands.includes('npm ci --omit=dev --ignore-scripts --no-bin-links --os=darwin --cpu=arm64'));
  const archive = `${built}.tar.gz`;
  assert.equal(await readFile(`${archive}.sha256`, 'utf8'), `${sha256(await readFile(archive))}  tutti-bot-osx-arm64.tar.gz\n`);
  const unpacked = join(folder, 'unpacked');
  await mkdir(unpacked);
  execFileSync('tar', ['-xzf', '../out/tutti-bot-osx-arm64.tar.gz'], { cwd: unpacked });
  assert.equal(await readFile(join(unpacked, 'tutti-bot-osx-arm64/wwwroot/index.html'), 'utf8'), 'page');
});

// Traces to: L2-073
test('a missing or damaged model file stops with its name and builds nothing', async (t) => {
  const { options, commands, folder } = await setUp(t);
  const { packageRelease } = await import('./package.mjs');
  const file = join(folder, 'model/model.onnx');

  await writeFile(file, 'w0rds');
  await assert.rejects(packageRelease(options), /model\.onnx .*checksum/);
  await rm(file);
  await assert.rejects(packageRelease(options), /model\.onnx is missing/);

  assert.deepEqual(commands, []);
  await assert.rejects(stat(options.out), { code: 'ENOENT' });
});

// Traces to: L2-073
test('a second run replaces the output folder, and a failed one leaves it whole', async (t) => {
  const { options, built } = await setUp(t);
  const { packageRelease } = await import('./package.mjs');
  await packageRelease(options);
  await write(join(built, 'stale.txt'), 'stale');
  const archive = await readFile(`${built}.tar.gz`);

  // Both npm builds succeed, so the failure comes while the old package is being replaced.
  const broken = async (command, ...rest) => {
    if (command === 'dotnet') throw new Error('the build broke');
    await options.run(command, ...rest);
  };
  await assert.rejects(packageRelease({ ...options, run: broken }), /the build broke/);
  assert.equal(await readFile(join(built, 'stale.txt'), 'utf8'), 'stale');
  assert.deepEqual(await readFile(`${built}.tar.gz`), archive);
  await packageRelease(options);

  await assert.rejects(stat(join(built, 'stale.txt')), { code: 'ENOENT' });
  assert.deepEqual((await readdir(options.out)).sort(),
    ['tutti-bot-osx-arm64', 'tutti-bot-osx-arm64.tar.gz', 'tutti-bot-osx-arm64.tar.gz.sha256']);
});

// Traces to: L2-073
test('a failed archive step leaves the old archive and its digest whole', async (t) => {
  const { options, built } = await setUp(t);
  const { packageRelease } = await import('./package.mjs');
  await packageRelease(options);
  const archive = await readFile(`${built}.tar.gz`);
  const digest = await readFile(`${built}.tar.gz.sha256`, 'utf8');

  // Stands in for a tar that stops after it has written part of the archive.
  const broken = async (command, args, cwd) => {
    if (command !== 'tar') return options.run(command, args, cwd);
    await writeFile(join(cwd, args[1]), 'part');
    throw new Error('the archive broke');
  };
  await assert.rejects(packageRelease({ ...options, run: broken }), /the archive broke/);

  assert.deepEqual(await readFile(`${built}.tar.gz`), archive);
  assert.equal(await readFile(`${built}.tar.gz.sha256`, 'utf8'), digest);
  assert.deepEqual((await readdir(options.out)).sort(),
    ['tutti-bot-osx-arm64', 'tutti-bot-osx-arm64.tar.gz', 'tutti-bot-osx-arm64.tar.gz.sha256']);
});
