// Run by `npm ci` (the prepare script): points this checkout at the tracked Git hooks.
import { execFileSync } from 'node:child_process';
import { existsSync } from 'node:fs';
import { fileURLToPath } from 'node:url';

const root = fileURLToPath(new URL('..', import.meta.url));
// A release package or a source archive has no .git, and an outer repository must not be changed.
if (existsSync(new URL('../.git', import.meta.url))) {
  execFileSync('git', ['config', 'core.hooksPath', '.githooks'], { cwd: root });
}
