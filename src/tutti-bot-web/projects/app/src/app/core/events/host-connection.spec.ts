// Traces to: L2-041 (the UI says when the host stops answering)
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { EventStream } from './event-stream';
import { FakeEventStream } from './fake-event-stream';
import { HostConnection } from './host-connection';

describe('HostConnection', () => {
  let stream: FakeEventStream;
  let connection: HostConnection;

  beforeEach(() => {
    vi.useFakeTimers();
    stream = new FakeEventStream();
    TestBed.configureTestingModule({
      providers: [provideRouter([]), { provide: EventStream, useValue: stream }],
    });
    connection = TestBed.inject(HostConnection);
    connection.start();
  });

  afterEach(() => {
    connection.stop();
    vi.useRealTimers();
  });

  async function emit(name: string, data?: unknown): Promise<void> {
    stream.emit(name, data);
    await vi.advanceTimersByTimeAsync(0);
  }

  it('counts the changes of each area', async () => {
    await emit('heartbeat');
    await emit('changed', { area: 'messages', botId: 'b' });

    expect(connection.revision('messages')).toBe(2);
    expect(connection.revision('bots')).toBe(1);
  });

  it('refreshes everything once a stream is open, as a change before that was not heard', async () => {
    expect(connection.revision('messages')).toBe(0);

    await emit('heartbeat');
    await emit('heartbeat');

    expect(connection.revision('messages')).toBe(1);
  });

  it('stays reachable while heartbeats arrive', async () => {
    for (let beat = 0; beat < 4; beat++) {
      await vi.advanceTimersByTimeAsync(5000);
      await emit('heartbeat');
    }

    expect(connection.reachable()).toBe(true);
  });

  it('is unreachable after ten seconds of silence, reconnects and refreshes everything', async () => {
    await emit('heartbeat');
    await vi.advanceTimersByTimeAsync(10_000);
    expect(connection.reachable()).toBe(false);

    await vi.advanceTimersByTimeAsync(1000);
    await emit('heartbeat');

    expect(stream.opened).toBe(2);
    expect(connection.reachable()).toBe(true);
    expect(connection.revision('bots')).toBe(2);
  });
});
