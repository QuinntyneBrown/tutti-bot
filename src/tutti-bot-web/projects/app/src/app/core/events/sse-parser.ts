import { type ServerEvent } from './server-event';

/** Turns the chunks of a `text/event-stream` body into events. */
export class SseParser {
  private buffer = '';

  push(chunk: string): ServerEvent[] {
    this.buffer = (this.buffer + chunk).replace(/\r\n/g, '\n');
    const blocks = this.buffer.split('\n\n');
    this.buffer = blocks.pop() ?? '';
    return blocks.flatMap((block) => this.read(block));
  }

  private read(block: string): ServerEvent[] {
    let name = 'message';
    const data: string[] = [];
    for (const line of block.split('\n')) {
      if (line.startsWith('event:')) name = line.slice(6).trim();
      else if (line.startsWith('data:')) data.push(line.slice(5).trimStart());
    }
    return data.length ? [{ name, data: data.join('\n') }] : [];
  }
}
