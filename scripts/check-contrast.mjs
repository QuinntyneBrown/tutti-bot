// Runs the design system's contrast check on the copied tokens, in both themes.
import { spawnSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';

const at = (path) => fileURLToPath(new URL(path, import.meta.url));
const args = [
  '-I',
  at('../.claude/skills/extracting-design-systems/scripts/check_contrast.py'),
  at('../docs/design-system/tokens/tokens.css'),
];

for (const python of ['python3', 'python']) {
  const run = spawnSync(python, args, { encoding: 'utf8' });
  if (run.error?.code === 'ENOENT' || run.status === 9009) continue;
  const output = `${run.stdout}${run.stderr}`;
  console.log(run.status === 0 ? `Contrast: ${output.trim().split('\n').at(-1)}` : output);
  process.exit(run.status ?? 1);
}
console.error('The contrast check needs Python 3.');
process.exit(1);
