import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { mkdtemp, readFile, readdir, realpath, rm, stat } from 'node:fs/promises';
import { tmpdir, userInfo } from 'node:os';
import { dirname, join } from 'node:path';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';
import { everything, releasePackage, seal, write } from './lib/release-package.mjs';

const installer = fileURLToPath(new URL('../installer/windows', import.meta.url));
const shell = ['pwsh', 'powershell'].find((name) =>
  spawnSync(name, ['-NoProfile', '-Command', 'exit 0'], { stdio: 'ignore' }).status === 0);
const skip = !shell && 'the Windows installer is not tested, because PowerShell is not on this computer';

/** An unpacked package of synthetic files, and a scheduler that knows Tutti's task and only records. */
async function setUp(t) {
  const folder = await realpath(await mkdtemp(join(tmpdir(), 'tutti-bot-windows-')));
  t.after(() => rm(folder, { recursive: true, force: true }));
  const [unpacked, home] = [join(folder, 'package'), join(folder, 'home & co')];
  await releasePackage(unpacked, 'win-x64', installer, 'TuttiBot.Host.exe');
  await write(join(home, 'keep.txt'), 'keep');
  const scheduler = join(folder, 'scheduler.ps1');
  await write(scheduler, `
Add-Content -LiteralPath '${join(folder, 'calls')}' -Value ($args -join '|')
if ($args[0] -eq '/Create') { Copy-Item -LiteralPath $args[4] -Destination '${join(folder, 'task.xml')}' }
exit $(if (Test-Path -LiteralPath '${join(folder, 'no-tutti')}') { 1 } else { 0 })
`);
  const [program, data] = [join(home, 'Programs/TuttiBot'), join(home, 'TuttiBot')];
  return {
    unpacked,
    home,
    program,
    data,
    task: async () => (await readFile(join(folder, 'task.xml'), 'utf16le')).replace('\uFEFF', ''),
    withoutTutti: () => write(join(folder, 'no-tutti'), ''),
    calls: async () => (await readFile(join(folder, 'calls'), 'utf8').catch(() => '')).split(/\r?\n/).filter(Boolean),
    run(args = [], env = {}) {
      const { status, stdout, stderr } = spawnSync(shell, [
        '-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', join(unpacked, 'installer/install.ps1'),
        '-Scheduler', scheduler, '-InstallDir', program, '-DataDir', data, ...args,
      ], { encoding: 'utf8', env: { ...process.env, ...env } });
      return { status, stdout, stderr };
    },
  };
}

// Traces to: L2-055
test('a dry run lists every file and task and changes nothing', { skip }, async (t) => {
  const windows = await setUp(t);
  const before = await everything(windows.home);

  const { status, stdout, stderr } = windows.run(['-DryRun']);

  assert.equal(status, 0, stderr);
  for (const path of [
    ...['TuttiBot.Host.exe', 'sidecar/sidecar.js', 'manifest.json', 'install.json'].map((file) => join(windows.program, file)),
    windows.data, process.execPath, 'task     Tutti Bot, which starts',
  ]) {
    assert.ok(stdout.includes(path), `${path} is not listed:\n${stdout}`);
  }
  assert.deepEqual(await everything(windows.home), before);
  assert.deepEqual(await windows.calls(), ['/Query|/TN|Tutti Node']);
});

// Traces to: L2-055, L2-057
test('the task runs at sign-in without elevation, and a second run leaves one task', { skip }, async (t) => {
  const windows = await setUp(t);

  const first = windows.run();
  assert.equal(first.status, 0, first.stderr);
  await write(join(windows.data, 'tutti-bot.db'), 'data');
  await write(join(windows.unpacked, 'TuttiBot.Host.exe'), 'newer host');
  await rm(join(windows.unpacked, 'sidecar'), { recursive: true });
  await seal(windows.unpacked, 'win-x64');
  const second = windows.run();
  assert.equal(second.status, 0, second.stderr);

  const task = await windows.task();
  // Only a sign-in of this user triggers it: no start with the computer, and no password kept for it.
  assert.deepEqual([...task.matchAll(/<(\w+Trigger)>/g)].map(([, name]) => name), ['LogonTrigger']);
  assert.match(task, /<LogonType>InteractiveToken<\/LogonType>\s*<RunLevel>LeastPrivilege<\/RunLevel>/);
  if (process.platform !== 'win32') assert.equal(task.split(`<UserId>${userInfo().username}</UserId>`).length, 3);
  const program = windows.program.replace('&', '&amp;');
  assert.ok(task.includes(`<Command>${join(program, 'TuttiBot.Host.exe')}</Command>`), task);
  assert.ok(task.includes(`<Arguments>run --hidden --data &quot;${windows.data.replace('&', '&amp;')}&quot;</Arguments>`), task);
  const once = ['/Query|/TN|Tutti Node', '/End|/TN|Tutti Bot', '/Create|/TN|Tutti Bot|/XML', '/Run|/TN|Tutti Bot'];
  assert.deepEqual((await windows.calls()).map((call) => call.replace(/(\/XML)\|.*\|\/F$/, '$1')), [...once, ...once]);
  assert.doesNotMatch(await readFile(join(installer, 'install.ps1'), 'utf8'), /RunAs|HighestAvailable|New-Service|HKLM/i);

  assert.deepEqual(JSON.parse(await readFile(join(windows.program, 'install.json'), 'utf8')), { node: process.execPath });
  assert.equal(await readFile(join(windows.program, 'TuttiBot.Host.exe'), 'utf8'), 'newer host');
  assert.equal((await everything(windows.program)).includes('sidecar'), false);
  assert.equal(await readFile(join(windows.data, 'tutti-bot.db'), 'utf8'), 'data');
  assert.deepEqual(await readdir(dirname(windows.program)), ['TuttiBot']);
});

// Traces to: L2-055
test('anything missing or unexpected is named before the first change', { skip }, async (t) => {
  const windows = await setUp(t);
  const before = await everything(windows.home);
  const refused = async (reason, args, env) => {
    const { status, stderr } = windows.run(args, env);
    assert.equal(status, 1);
    assert.match(stderr, reason);
    assert.match(stderr, /Nothing was changed/);
    assert.deepEqual(await everything(windows.home), before);
    assert.ok((await windows.calls()).every((call) => call.startsWith('/Query')));
  };

  // The shell itself is started by its full path, so that only Node is missing from PATH.
  const path = Object.keys(process.env).find((name) => name.toUpperCase() === 'PATH');
  const folders = process.env[path].split(process.platform === 'win32' ? ';' : ':');
  const nodes = await Promise.all(folders.map(async (folder) => (await readdir(folder).catch(() => [])).some((file) => /^node(\.exe)?$/.test(file))));
  await refused(/Node\.js 22 or later is missing/, [], { [path]: folders.filter((_, i) => !nodes[i]).join(process.platform === 'win32' ? ';' : ':') });
  await refused(/Tutti is missing: there is no .*nowhere/, ['-TuttiPath', join(windows.home, 'nowhere')]);
  await windows.withoutTutti();
  await refused(/Tutti is missing: there is no task 'Tutti Node'/);
  await write(join(windows.unpacked, 'TuttiBot.Host.exe'), 'changed');
  await refused(/TuttiBot\.Host\.exe is damaged/, ['-TuttiPath', windows.home]);
});

// Traces to: L2-055
test('upgrade replaces program files while keeping data and settings', { skip }, async (t) => {
  const windows = await setUp(t);

  const missing = windows.run(['-Upgrade']);
  assert.equal(missing.status, 1);
  assert.match(missing.stderr, /not installed/i);
  assert.match(missing.stderr, /Nothing was changed/);

  assert.equal(windows.run().status, 0);
  await write(join(windows.data, 'tutti-bot.db'), 'db-v1');
  await write(join(windows.data, 'settings.json'), '{"theme":"dark"}');
  await write(join(windows.unpacked, 'TuttiBot.Host.exe'), 'upgraded host');
  await seal(windows.unpacked, 'win-x64');

  const dry = windows.run(['-Upgrade', '-DryRun']);
  assert.equal(dry.status, 0, dry.stderr);
  assert.match(dry.stdout, /upgrade/i);
  assert.match(dry.stdout, /data.*kept|keep.*data/i);
  assert.equal(await readFile(join(windows.program, 'TuttiBot.Host.exe'), 'utf8'), 'host');

  const upgraded = windows.run(['-Upgrade']);
  assert.equal(upgraded.status, 0, upgraded.stderr);
  assert.equal(await readFile(join(windows.program, 'TuttiBot.Host.exe'), 'utf8'), 'upgraded host');
  assert.equal(await readFile(join(windows.data, 'tutti-bot.db'), 'utf8'), 'db-v1');
  assert.equal(await readFile(join(windows.data, 'settings.json'), 'utf8'), '{"theme":"dark"}');
});

// Traces to: L2-055
test('uninstall removes task and program files while keeping data unless RemoveData is set', { skip }, async (t) => {
  const windows = await setUp(t);

  const bad = windows.run(['-RemoveData']);
  assert.equal(bad.status, 1);
  assert.match(bad.stderr, /-RemoveData.*-Uninstall/i);
  assert.match(bad.stderr, /Nothing was changed/);

  assert.equal(windows.run().status, 0);
  await write(join(windows.data, 'tutti-bot.db'), 'keep-me');

  const dry = windows.run(['-Uninstall', '-DryRun']);
  assert.equal(dry.status, 0, dry.stderr);
  assert.match(dry.stdout, /Dry run/i);
  assert.ok((await everything(windows.program)).includes('TuttiBot.Host.exe'));
  assert.equal(await readFile(join(windows.data, 'tutti-bot.db'), 'utf8'), 'keep-me');

  const removed = windows.run(['-Uninstall']);
  assert.equal(removed.status, 0, removed.stderr);
  const calls = await windows.calls();
  assert.ok(calls.includes('/End|/TN|Tutti Bot'), calls.join('\n'));
  assert.ok(calls.includes('/Delete|/TN|Tutti Bot|/F'), calls.join('\n'));
  assert.equal(await stat(windows.program).catch(() => null), null);
  assert.equal(await readFile(join(windows.data, 'tutti-bot.db'), 'utf8'), 'keep-me');

  // Reinstall and uninstall with -RemoveData
  assert.equal(windows.run().status, 0);
  const purged = windows.run(['-Uninstall', '-RemoveData']);
  assert.equal(purged.status, 0, purged.stderr);
  assert.equal(await stat(windows.program).catch(() => null), null);
  assert.equal(await stat(windows.data).catch(() => null), null);
});
