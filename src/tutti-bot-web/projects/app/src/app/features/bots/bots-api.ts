import { HttpClient, httpResource } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { type Observable } from 'rxjs';
import { type Bot } from './bot';
import { type NewBot } from './new-bot';

@Injectable({ providedIn: 'root' })
export class BotsApi {
  private readonly http = inject(HttpClient);

  list() {
    return httpResource<Bot[]>(() => '/api/bots');
  }

  one(botId: () => string) {
    return httpResource<Bot>(() => `/api/bots/${encodeURIComponent(botId())}`);
  }

  create(bot: NewBot): Observable<Bot> {
    return this.http.post<Bot>('/api/bots', bot);
  }
}
