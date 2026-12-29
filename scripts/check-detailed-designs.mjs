// Verifies docs/detailed-designs against docs/specs/L2.md: every requirement in one feature with its exact
// text and parent, one scenario for each acceptance criterion, resolving links, and rendered diagrams.
import { spawnSync } from 'node:child_process';
import { existsSync, readdirSync, readFileSync, statSync } from 'node:fs';
import { dirname, join, relative } from 'node:path';
import { fileURLToPath } from 'node:url';

const root = join(dirname(fileURLToPath(import.meta.url)), '..');
const designs = join(root, 'docs/detailed-designs');
const problems = [];

const requirements = new Map();
for (const block of readFileSync(join(root, 'docs/specs/L2.md'), 'utf8').replace(/\r\n/g, '\n').split(/\n(?=## L2-)/)) {
  const id = /^## (L2-\d+):/.exec(block)?.[1];
  if (!id) continue;
  const [head, criteria] = block.split('**Acceptance Criteria:**');
  requirements.set(id, {
    parent: /\*\*Traces to:\*\* (L1-\d+)/.exec(head)[1],
    text: head.trim().split('\n\n').filter((part) => !part.startsWith('**') && !part.startsWith('## ')).join(' '),
    criteria: criteria.split('\n---')[0].match(/^\d+\. Given/gm).length,
  });
}

const walk = (folder) => readdirSync(folder, { withFileTypes: true })
  .flatMap((entry) => (entry.isDirectory() ? walk(join(folder, entry.name)) : [join(folder, entry.name)]));
const files = walk(designs);
const designed = new Map();
const scenarios = new Map();

for (const file of files) {
  const name = relative(root, file);
  if (file.endsWith('.puml')) {
    const png = file.replace(/\.puml$/, '.png');
    if (!existsSync(png) || statSync(png).size === 0) problems.push(`${name}: not rendered`);
    const source = readFileSync(file, 'utf8');
    if (file.includes('/c4-') && !source.includes('!include <C4/')) problems.push(`${name}: no C4 include`);
    continue;
  }
  if (!file.endsWith('.md')) continue;
  const text = readFileSync(file, 'utf8').replace(/\r\n/g, '\n');

  for (const [, target] of text.matchAll(/\]\(([^)#]+)(?:#[^)]*)?\)/g)) {
    if (!/^[a-z]+:/.test(target) && !existsSync(join(dirname(file), target))) problems.push(`${name}: broken link ${target}`);
  }

  if (file.endsWith('README.md') && dirname(file) !== designs) {
    const headings = [...text.matchAll(/^## (.*)$/gm)].map((match) => match[1]).join(', ');
    if (headings !== 'Overview, Description, Requirements, Diagrams') problems.push(`${name}: headings are ${headings}`);
    for (const [, id, parent, wording] of text.matchAll(/^\| `(L2-\d+)` \| `(L1-\d+)` \| (.*) \|$/gm)) {
      if (designed.has(id)) problems.push(`${name}: ${id} is also in ${designed.get(id)}`);
      designed.set(id, name);
      const requirement = requirements.get(id);
      if (!requirement) problems.push(`${name}: unknown ${id}`);
      else if (requirement.parent !== parent || requirement.text !== wording) problems.push(`${name}: ${id} differs from L2.md`);
    }
  }

  if (file.endsWith('tests.md')) {
    for (const [, number, criterion, ac] of text.matchAll(/^\| TS-(\d+)-(\d+) \| (\d+) \|/gm)) {
      const id = `L2-${number}`;
      if (criterion !== ac) problems.push(`${name}: TS-${number}-${criterion} names criterion ${ac}`);
      scenarios.set(id, [...(scenarios.get(id) ?? []), Number(criterion)]);
    }
  }
}

// PlantUML renders a syntax error as a picture and can still succeed, so the sources are checked too.
const sources = files.filter((file) => file.endsWith('.puml'));
const checked = spawnSync('plantuml', ['-checkonly', ...sources], { encoding: 'utf8', input: '' });
if (checked.error) console.warn('PlantUML not found: diagram syntax was not checked.');
else if (checked.status !== 0) problems.push(`diagram syntax errors:\n${checked.stdout}${checked.stderr}`);

let total = 0;
for (const [id, { criteria }] of requirements) {
  total += criteria;
  if (!designed.has(id)) problems.push(`${id}: no design`);
  const expected = Array.from({ length: criteria }, (_, index) => index + 1).join();
  const found = (scenarios.get(id) ?? []).join();
  if (found !== expected) problems.push(`${id}: ${criteria} criteria, scenarios ${found || 'none'}`);
}

if (problems.length) {
  console.error(problems.join('\n'));
  process.exit(1);
}
console.log(`Detailed designs: ${requirements.size} requirements, ${total} scenarios, ${sources.length} diagrams.`);
