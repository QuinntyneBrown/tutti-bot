import type { StartLine } from './start-line.js';

export function parseStartLine(line: string): StartLine {
  const value = JSON.parse(line) as Partial<StartLine>;
  const text = [value.secret, value.stateKey, value.hostUrl, value.stateDir];
  if (value.protocol !== 1 || !text.every((field) => typeof field === 'string' && field)) {
    throw new Error('The start line is not one this sidecar understands.');
  }
  const host = new URL(value.hostUrl!);
  if (host.protocol !== 'http:' || host.hostname !== '127.0.0.1') {
    throw new Error('The host must be on the loopback interface.');
  }
  return value as StartLine;
}
