import { DestroyRef, Injectable, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Session } from '../session/session';
import { AREAS, type Area } from './area';
import { EventStream } from './event-stream';
import { EventStreamRefused } from './event-stream-refused';
import { type ServerEvent } from './server-event';

const SILENCE_MS = 10_000;
const RETRY_MS = 1_000;

/**
 * Follows the host's events. The host sends a heartbeat every 5 s, so 10 s of silence means it has
 * stopped answering. The first event of each stream counts as a change to everything, because what
 * changed between a screen's first read and the opening of the stream was not heard.
 */
@Injectable({ providedIn: 'root' })
export class HostConnection {
  private readonly stream = inject(EventStream);
  private readonly session = inject(Session);
  private readonly router = inject(Router);

  private readonly answering = signal(true);
  private readonly revisions = signal<Record<Area, number>>({
    messages: 0,
    bots: 0,
    work: 0,
    approvals: 0,
    health: 0,
    memories: 0,
    records: 0,
    meetings: 0,
  });
  private readonly heard = signal<Date | null>(null);
  private run: AbortController | null = null;
  private attempt: AbortController | null = null;
  private silence: ReturnType<typeof setTimeout> | undefined;

  readonly reachable = this.answering.asReadonly();

  /** When the host was last heard, so what a screen shows is no newer. */
  readonly heardAt = this.heard.asReadonly();

  constructor() {
    inject(DestroyRef).onDestroy(() => this.stop());
  }

  /** A number that rises each time the area changes. */
  revision(area: Area): number {
    return this.revisions()[area];
  }

  start(): void {
    if (this.run) return;
    this.run = new AbortController();
    this.listenForSilence();
    void this.follow(this.run.signal);
  }

  stop(): void {
    clearTimeout(this.silence);
    this.run?.abort();
    this.attempt?.abort();
    this.run = null;
    this.answering.set(true);
  }

  private async follow(stopped: AbortSignal): Promise<void> {
    while (!stopped.aborted) {
      this.attempt = new AbortController();
      try {
        let open = false;
        for await (const event of this.stream.read(this.attempt.signal)) {
          if (!open) this.bump(...AREAS);
          open = true;
          this.receive(event);
        }
      } catch (error) {
        if (error instanceof EventStreamRefused && error.status === 401) {
          this.stop();
          this.session.end();
          void this.router.navigate(['/sign-in'], { fragment: 'expired' });
          return;
        }
      }
      await new Promise((resolve) => setTimeout(resolve, RETRY_MS));
    }
  }

  private receive(event: ServerEvent): void {
    this.listenForSilence();
    this.answering.set(true);
    this.heard.set(new Date());
    if (event.name === 'changed') {
      this.bump((JSON.parse(event.data) as { area: Area }).area);
    }
  }

  private listenForSilence(): void {
    clearTimeout(this.silence);
    this.silence = setTimeout(() => {
      this.answering.set(false);
      this.attempt?.abort();
    }, SILENCE_MS);
  }

  private bump(...areas: Area[]): void {
    this.revisions.update((current) => {
      const next = { ...current };
      for (const area of areas) next[area] += 1;
      return next;
    });
  }
}
