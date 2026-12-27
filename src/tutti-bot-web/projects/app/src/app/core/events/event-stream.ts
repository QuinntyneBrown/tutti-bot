import { Injectable, inject } from '@angular/core';
import { Session } from '../session/session';
import { SESSION_HEADER } from '../session/session-header';
import { EventStreamRefused } from './event-stream-refused';
import { type ServerEvent } from './server-event';
import { SseParser } from './sse-parser';

/** `GET /api/events`, read with fetch because `EventSource` cannot send the token header. */
@Injectable({ providedIn: 'root' })
export class EventStream {
  private readonly session = inject(Session);

  async *read(signal: AbortSignal): AsyncGenerator<ServerEvent> {
    const response = await fetch('/api/events', {
      headers: { [SESSION_HEADER]: this.session.token() ?? '' },
      signal,
    });
    if (!response.ok || !response.body) throw new EventStreamRefused(response.status);
    const reader = response.body.pipeThrough(new TextDecoderStream()).getReader();
    const parser = new SseParser();
    for (let chunk = await reader.read(); !chunk.done; chunk = await reader.read()) {
      yield* parser.push(chunk.value);
    }
  }
}
