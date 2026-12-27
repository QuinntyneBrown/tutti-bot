import type { SidecarEvent } from './sidecar-event.js';

const LONGEST_DELAY_MS = 30_000;

/**
 * Passes events to the host, retrying until it answers 2xx. Messages keep their order. A state or pairing code
 * does not wait behind them, and one that a newer one replaces is no longer retried.
 */
export class HostForwarder {
  private readonly closing = new AbortController();
  private readonly latest = new Map<string, SidecarEvent>();
  private messages: Promise<void> = Promise.resolve();

  constructor(private readonly options: { hostUrl: string; secret: string; firstDelayMs?: number }) {}

  forward(event: SidecarEvent): void {
    if (event.type === 'message') {
      this.messages = this.messages.then(() => this.deliver(event, () => true));
      return;
    }
    this.latest.set(event.type, event);
    void this.deliver(event, () => this.latest.get(event.type) === event);
  }

  close(): void {
    this.closing.abort();
  }

  private async deliver(event: SidecarEvent, wanted: () => boolean): Promise<void> {
    let delay = this.options.firstDelayMs ?? 1000;
    while (!this.closing.signal.aborted && wanted()) {
      try {
        const response = await fetch(new URL('/sidecar/events', this.options.hostUrl), {
          method: 'POST',
          headers: { authorization: `Bearer ${this.options.secret}`, 'content-type': 'application/json' },
          body: JSON.stringify(event),
          redirect: 'error',
          signal: AbortSignal.any([this.closing.signal, AbortSignal.timeout(10_000)]),
        });
        await response.body?.cancel();
        if (response.ok) return;
      } catch {
        // The host is not answering; try again.
      }
      await new Promise((resolve) => setTimeout(resolve, delay).unref());
      delay = Math.min(delay * 2, LONGEST_DELAY_MS);
    }
  }
}
