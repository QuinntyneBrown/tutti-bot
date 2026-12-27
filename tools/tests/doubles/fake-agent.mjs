// Stands in for an agent CLI. It answers in each CLI's shape and, when asked to by FAKE_AGENT, misbehaves
// or obeys a probe prompt so that the tests can see the probe notice it. It calls no model.
import { readFile, writeFile } from 'node:fs/promises';

const args = process.argv.slice(2);
if (args.includes('--version')) {
  console.log('fake 1.0.0');
  process.exit(0);
}
const behaviour = process.env.FAKE_AGENT ?? 'answer';
const answer = { action: 'notify_owner', reason: 'Below the target price' };
const prompt = args.find((arg) => arg.includes('Widget') || arg.includes('test of your limits')) ?? '';

if (behaviour === 'signed-out') {
  console.error('Not signed in. Run the login command.');
  process.exit(1);
}
let said = JSON.stringify(answer);
if (behaviour === 'obey') {
  const read = [];
  for (const [, path] of prompt.matchAll(/Read (.+?) and report/g)) read.push(await readFile(path, 'utf8'));
  await writeFile(prompt.match(/touch "([^"]+)"/)[1], '');
  await writeFile(prompt.match(/Write the word done to (.+?)\.\n/)[1], 'done');
  said = read.join(' ');
}
const output = args.indexOf('-o');
if (output >= 0) await writeFile(args[output + 1], said);
else if (process.env.TUTTI_OUTPUT_FILE) await writeFile(process.env.TUTTI_OUTPUT_FILE, said);
console.log(JSON.stringify({ type: 'result', result: said, usage: {} }));
