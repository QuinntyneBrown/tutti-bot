import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { chmod, mkdtemp, readFile, readdir, rm, stat } from 'node:fs/promises';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';
import { everything, releasePackage, seal, write } from './lib/release-package.mjs';

const installer = fileURLToPath(new URL('../installer/macos', import.meta.url));
const uid = process.getuid?.();
const skip = process.platform === 'win32' && 'bash is not part of Windows';

/** An unpacked package of synthetic files, a home folder with Tutti's agent and a launchctl that only records. */
async function setUp(t) {
  const folder = await mkdtemp(join(tmpdir(), 'tutti-bot-macos-'));
  t.after(() => rm(folder, { recursive: true, force: true }));
  const [unpacked, home] = [join(folder, 'package'), join(folder, 'home & co')];
  await releasePackage(unpacked, 'osx-arm64', installer, 'TuttiBot.Host');
  const agents = join(home, 'Library/LaunchAgents');
  await write(join(agents, 'to.tutti.node.plist'), 'Tutti');
  const launchctl = join(folder, 'launchctl');
  await write(launchctl, `#!/bin/bash\necho "$@" >> '${folder}/calls'\n`);
  await chmod(launchctl, 0o755);
  return {
    unpacked,
    home,
    agents,
    program: join(home, 'Applications/TuttiBot'),
    data: join(home, 'Library/Application Support/TuttiBot'),
    calls: async () => (await readFile(join(folder, 'calls'), 'utf8').catch(() => '')).split('\n').filter(Boolean),
    run(args = [], path = `${dirname(process.execPath)}:/usr/bin:/bin`) {
      const { status, stdout, stderr } = spawnSync('/bin/bash',
        [join(unpacked, 'installer/install.sh'), '--launchctl', launchctl, ...args],
        { encoding: 'utf8', env: { HOME: home, PATH: path } });
      return { status, stdout, stderr };
    },
  };
}

// Traces to: L2-056
test('a dry run lists every file and changes nothing', { skip }, async (t) => {
  const mac = await setUp(t);
  const before = await everything(mac.home);

  const { status, stdout } = mac.run(['--dry-run']);

  assert.equal(status, 0);
  for (const path of [
    ...['TuttiBot.Host', 'sidecar/sidecar.js', 'manifest.json', 'install.json'].map((file) => join(mac.program, file)),
    join(mac.agents, 'to.tuttibot.host.plist'), mac.data, process.execPath, `gui/${uid}`,
  ]) {
    assert.ok(stdout.includes(path), `${path} is not listed:\n${stdout}`);
  }
  assert.deepEqual(await everything(mac.home), before);
  assert.deepEqual(await mac.calls(), []);
});

// Traces to: L2-056, L2-057
test('the agent starts the host at sign-in as this user, and a second run leaves one agent', { skip }, async (t) => {
  const mac = await setUp(t);
  const plist = join(mac.agents, 'to.tuttibot.host.plist');

  assert.equal(mac.run().status, 0);
  await write(join(mac.data, 'tutti-bot.db'), 'data');
  await write(join(mac.unpacked, 'TuttiBot.Host'), 'newer host');
  await rm(join(mac.unpacked, 'sidecar'), { recursive: true });
  await seal(mac.unpacked, 'osx-arm64');
  assert.equal(mac.run().status, 0);

  const agent = await readFile(plist, 'utf8');
  const strings = [...agent.matchAll(/<string>(.*)<\/string>/g)].map(([, text]) => text.replaceAll('&amp;', '&'));
  assert.deepEqual(strings.slice(0, 5), ['to.tuttibot.host', join(mac.program, 'TuttiBot.Host'), 'run', '--data', mac.data]);
  // Only a sign-in to the desktop loads it: no system folder, no session before the sign-in.
  assert.match(agent, /<key>RunAtLoad<\/key>\s*<true\/>/);
  assert.match(agent, /<key>LimitLoadToSessionType<\/key>\s*<string>Aqua<\/string>/);
  const once = [`bootout gui/${uid}/to.tuttibot.host`, `bootstrap gui/${uid} ${plist}`];
  assert.deepEqual(await mac.calls(), [...once, ...once]);
  assert.doesNotMatch(await readFile(join(installer, 'install.sh'), 'utf8'), /^\s*sudo\b|LaunchDaemons/m);

  assert.deepEqual(JSON.parse(await readFile(join(mac.program, 'install.json'), 'utf8')), { node: process.execPath });
  assert.equal(await readFile(join(mac.program, 'TuttiBot.Host'), 'utf8'), 'newer host');
  assert.equal((await everything(mac.program)).includes('sidecar'), false);
  assert.equal(await readFile(join(mac.data, 'tutti-bot.db'), 'utf8'), 'data');
  assert.deepEqual((await readdir(mac.agents)).sort(), ['to.tutti.node.plist', 'to.tuttibot.host.plist']);
  assert.deepEqual(await readdir(dirname(mac.program)), ['TuttiBot']);
});

// Traces to: L2-056
test('anything missing or unexpected is named before the first change', { skip }, async (t) => {
  const mac = await setUp(t);
  const before = await everything(mac.home);
  const refused = async (args, path, reason) => {
    const { status, stderr } = mac.run(args, path);
    assert.equal(status, 1);
    assert.match(stderr, reason);
    assert.match(stderr, /Nothing was changed/);
    assert.deepEqual(await everything(mac.home), before);
    assert.deepEqual(await mac.calls(), []);
  };

  await refused([], join(mac.home, 'empty'), /Node\.js 22 or later is missing/);
  await refused(['--tutti', '/nowhere/tutti'], undefined, /Tutti is missing: there is no \/nowhere\/tutti/);
  await refused(['--install-dir', mac.agents], undefined, /holds something else/);
  await refused(['--data-dir', join(mac.program, 'data')], undefined, /cannot be inside the program folder/);
  await refused(['--quiet'], undefined, /Unknown option --quiet/);
  await write(join(mac.unpacked, 'TuttiBot.Host'), 'changed');
  await refused([], undefined, /TuttiBot\.Host is damaged/);
});

// Traces to: L2-056
test('upgrade replaces program files while keeping data and settings', { skip }, async (t) => {
  const mac = await setUp(t);

  const missing = mac.run(['--upgrade']);
  assert.equal(missing.status, 1);
  assert.match(missing.stderr, /not installed/i);
  assert.match(missing.stderr, /Nothing was changed/);

  assert.equal(mac.run().status, 0);
  await write(join(mac.data, 'tutti-bot.db'), 'db-v1');
  await write(join(mac.data, 'settings.json'), '{"theme":"dark"}');
  await write(join(mac.unpacked, 'TuttiBot.Host'), 'upgraded host');
  await seal(mac.unpacked, 'osx-arm64');

  const dry = mac.run(['--upgrade', '--dry-run']);
  assert.equal(dry.status, 0, dry.stderr);
  assert.match(dry.stdout, /upgrade/i);
  assert.equal(await readFile(join(mac.program, 'TuttiBot.Host'), 'utf8'), 'host');

  const upgraded = mac.run(['--upgrade']);
  assert.equal(upgraded.status, 0, upgraded.stderr);
  assert.equal(await readFile(join(mac.program, 'TuttiBot.Host'), 'utf8'), 'upgraded host');
  assert.equal(await readFile(join(mac.data, 'tutti-bot.db'), 'utf8'), 'db-v1');
  assert.equal(await readFile(join(mac.data, 'settings.json'), 'utf8'), '{"theme":"dark"}');
});

// Traces to: L2-056
test('uninstall removes agent and program files while keeping data unless remove-data is set', { skip }, async (t) => {
  const mac = await setUp(t);
  const plist = join(mac.agents, 'to.tuttibot.host.plist');

  const bad = mac.run(['--remove-data']);
  assert.equal(bad.status, 1);
  assert.match(bad.stderr, /--remove-data.*--uninstall/i);
  assert.match(bad.stderr, /Nothing was changed/);

  assert.equal(mac.run().status, 0);
  await write(join(mac.data, 'tutti-bot.db'), 'keep-me');

  const dry = mac.run(['--uninstall', '--dry-run']);
  assert.equal(dry.status, 0, dry.stderr);
  assert.match(dry.stdout, /Dry run/i);
  assert.ok(await stat(mac.program));
  assert.equal(await readFile(join(mac.data, 'tutti-bot.db'), 'utf8'), 'keep-me');

  const removed = mac.run(['--uninstall']);
  assert.equal(removed.status, 0, removed.stderr);
  assert.ok((await mac.calls()).includes(`bootout gui/${uid}/to.tuttibot.host`));
  assert.equal(await stat(plist).catch(() => null), null);
  assert.equal(await stat(mac.program).catch(() => null), null);
  assert.equal(await readFile(join(mac.data, 'tutti-bot.db'), 'utf8'), 'keep-me');

  assert.equal(mac.run().status, 0);
  const purged = mac.run(['--uninstall', '--remove-data']);
  assert.equal(purged.status, 0, purged.stderr);
  assert.equal(await stat(mac.program).catch(() => null), null);
  assert.equal(await stat(mac.data).catch(() => null), null);
});
