// Traces to: L2-041 (the UI follows changes)
import { SseParser } from './sse-parser';

describe('SseParser', () => {
  it('reads an event split across chunks', () => {
    const parser = new SseParser();

    expect(parser.push('event: chan')).toEqual([]);
    expect(parser.push('ged\ndata: {"area":"bots"}\n\n')).toEqual([
      { name: 'changed', data: '{"area":"bots"}' },
    ]);
  });

  it('reads several events and either line ending, and skips comments', () => {
    const events = new SseParser().push(
      ': hi\r\n\r\nevent: heartbeat\r\ndata: {}\r\n\r\ndata: x\n\n',
    );

    expect(events).toEqual([
      { name: 'heartbeat', data: '{}' },
      { name: 'message', data: 'x' },
    ]);
  });
});
