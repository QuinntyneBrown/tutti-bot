// The mock set as its manifest describes it, and the design states docs/designs.md indexes.
import { readFileSync } from 'node:fs';
import path from 'node:path';
import { pathToFileURL } from 'node:url';
import { repoRoot } from './site.mjs';

const folders = { page: 'pages', dialog: 'dialogs', notification: 'notifications' };

export const mocksRoot = path.join(repoRoot, 'docs', 'mocks');

export const manifest = JSON.parse(readFileSync(path.join(mocksRoot, 'manifest.json'), 'utf8'));

export const mocks = manifest.screens.flatMap((screen) =>
  screen.states.map((state) => ({
    screen,
    state,
    path: `${folders[screen.kind]}/${screen.id}/${state}.html`,
    design: screen.design[state],
  })),
);

export const mockUrl = (file) => pathToFileURL(path.join(mocksRoot, file)).href;

/** Every "Screen/state" row of the screen index. */
export function designStates() {
  const index = readFileSync(path.join(repoRoot, 'docs', 'designs.md'), 'utf8').split('## Screen index')[1];
  const states = [];
  let screen = '';
  for (const line of index.split('\n')) {
    if (line.startsWith('#### ')) screen = line.slice(5).trim();
    const row = line.match(/^\| `([a-z0-9-]+)` \|/);
    if (row) states.push(`${screen}/${row[1]}`);
  }
  return states;
}
