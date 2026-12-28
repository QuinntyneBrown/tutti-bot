import assert from 'node:assert/strict';
import { existsSync, readFileSync, readdirSync } from 'node:fs';
import { mkdir, mkdtemp, rm, writeFile } from 'node:fs/promises';
import { tmpdir } from 'node:os';
import { basename, dirname, join, relative } from 'node:path';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';

const root = fileURLToPath(new URL('../..', import.meta.url));
const web = join(root, 'src/tutti-bot-web');
const UTILITY = /^(@?tailwindcss|windicss|@?unocss|bootstrap|bulma|tachyons|primeflex|@ngneat\/tailwind)\b/;
// block, block__element, block--modifier, block__element--modifier
const BEM = /^[a-z][a-z0-9]*(-[a-z0-9]+)*(__[a-z0-9]+(-[a-z0-9]+)*)?(--[a-z0-9]+(-[a-z0-9]+)*)?$/;

const files = (folder, end) => readdirSync(folder, { recursive: true })
  .filter((name) => name.endsWith(end) && !name.includes('node_modules')).map((name) => join(folder, name));

/** What breaks the rules of AGENTS.md for components, in an Angular workspace. */
function faults(workspace) {
  const found = [];
  const { dependencies, devDependencies } = JSON.parse(readFileSync(join(workspace, 'package.json'), 'utf8'));
  for (const name of Object.keys({ ...dependencies, ...devDependencies })) {
    if (UTILITY.test(name)) found.push(`package.json: ${name} is a utility-class framework`);
  }
  const projects = join(workspace, 'projects');
  for (const file of files(projects, '.ts').filter((name) => !name.endsWith('.spec.ts'))) {
    const text = readFileSync(file, 'utf8');
    if (!/^@Component\(/m.test(text)) continue;
    const say = (what) => found.push(`${relative(workspace, file)}: ${what}`);
    const name = basename(file, '.ts');
    if (basename(dirname(file)) !== name) say('has no folder of its own');
    for (const part of ['html', 'scss']) if (!existsSync(join(dirname(file), `${name}.${part}`))) say(`has no .${part} file`);
    if (/^\s*(template|styles)\s*:/m.test(text)) say('has an inline template or style');
    if (text.match(/^@Component\(/gm).length > 1) say('holds more than one component');
  }
  for (const file of files(join(projects, 'app'), '.html')) {
    for (const [, names] of readFileSync(file, 'utf8').matchAll(/\sclass="([^"]*)"/g)) {
      for (const name of names.split(/\s+/)) {
        if (name && !BEM.test(name)) found.push(`${relative(workspace, file)}: ${name} is not a BEM name`);
      }
    }
  }
  return found;
}

// Traces to: L2-043
test('each component has its own folder and three files and no utility-class framework', () => {
  assert.deepEqual(faults(web), []);
});

// Traces to: L2-043
test('a planted inline template, shared folder, class name or utility framework is found', async (t) => {
  const workspace = await mkdtemp(join(tmpdir(), 'tutti-bot-structure-'));
  t.after(() => rm(workspace, { recursive: true, force: true }));
  const feature = join(workspace, 'projects/app/src/feature');
  await mkdir(feature, { recursive: true });
  await writeFile(join(workspace, 'package.json'), '{ "devDependencies": { "tailwindcss": "4" } }');
  await writeFile(join(feature, 'planted.ts'), "@Component({\n  template: '<p></p>',\n})\nexport class Planted {}\n");
  await writeFile(join(feature, 'planted.html'), '<p class="flex planted__text md:w-full"></p>');

  const page = join('projects/app/src/feature', 'planted');
  assert.deepEqual(faults(workspace), [
    'package.json: tailwindcss is a utility-class framework',
    `${page}.ts: has no folder of its own`,
    `${page}.ts: has no .scss file`,
    `${page}.ts: has an inline template or style`,
    `${page}.html: md:w-full is not a BEM name`,
  ]);
});

// Traces to: L2-041
test('the journey of the screens opens every route by its address', () => {
  const app = join(web, 'projects/app/src/app');
  const paths = files(app, '.routes.ts')
    .flatMap((file) => [...readFileSync(file, 'utf8').matchAll(/\bpath: '([^']+)'/g)].map(([, path]) => path));
  const opened = readFileSync(join(root, 'tests/e2e/data/screens.ts'), 'utf8');
  const missing = paths.filter((path) => path !== '**' && !opened.includes(`'/${path}'`));

  assert.ok(paths.length > 15);
  assert.deepEqual(missing, []);
});
