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

  private url(botId: string): string {
    return `/api/bots/${encodeURIComponent(botId)}/messages`;
  }
}
