import { type ServerEvent } from './server-event';

/** A stream the test feeds by hand, in place of the host's. */
export class FakeEventStream {
  opened = 0;
  private push: ((event: ServerEvent) => void) | null = null;

  async *read(signal: AbortSignal): AsyncGenerator<ServerEvent> {
    this.opened += 1;
    while (!signal.aborted) {
      const event = await new Promise<ServerEvent | null>((resolve) => {
        this.push = resolve;
        signal.addEventListener('abort', () => resolve(null), { once: true });
      });
      if (event) yield event;
    }
  }

  emit(name: string, data: unknown = {}): void {
    this.push?.({ name, data: JSON.stringify(data) });
  }
}
