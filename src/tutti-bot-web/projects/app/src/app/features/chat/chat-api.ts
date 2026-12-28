import { HttpClient, httpResource } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { type Observable } from 'rxjs';
import { type Message } from './message';
import { type TranscriptPage } from './transcript-page';

@Injectable({ providedIn: 'root' })
export class ChatApi {
  private readonly http = inject(HttpClient);

  /** The newest page of the bot's messages. */
  latest(botId: () => string) {
    return httpResource<TranscriptPage>(() => this.url(botId()));
  }

  before(botId: string, messageId: string): Observable<TranscriptPage> {
    return this.http.get<TranscriptPage>(this.url(botId), { params: { before: messageId } });
  }

  send(botId: string, text: string): Observable<Message> {
    return this.http.post<Message>(this.url(botId), { text });
  }

  /** Sends a message once more that did not reach its other channel. */
  deliver(botId: string, messageId: string): Observable<void> {
    return this.http.post<void>(`${this.url(botId)}/${encodeURIComponent(messageId)}/deliver`, {});
  }

  /** Asks “How’s it going?”. The host answers in the chat, from what it has saved. */
  progress(botId: string): Observable<Message> {
    return this.http.post<Message>(`/api/bots/${encodeURIComponent(botId)}/progress`, {});
  }

  private url(botId: string): string {
    return `/api/bots/${encodeURIComponent(botId)}/messages`;
  }
}
