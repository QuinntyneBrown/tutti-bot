// The fake mail server in a process of its own, for tests in other languages. It prints its port and certificate,
// answers each line of input with the messages it was sent so far, and ends with its input.
import { createInterface } from 'node:readline';
import { startFakeSmtp } from './fake-smtp.mjs';

const smtp = await startFakeSmtp(JSON.parse(process.argv[2] ?? '{}'));
const say = (value) => process.stdout.write(`${JSON.stringify(value)}\n`);
say({ port: smtp.port, certificate: smtp.certificate });
for await (const _ of createInterface({ input: process.stdin })) say(smtp.messages);
await smtp.close();
