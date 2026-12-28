import { HttpClient, httpResource } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { type WatchItem } from './watch-item';

const address = (botId: string) => `/api/bots/${encodeURIComponent(botId)}/watchlist`;

@Injectable({ providedIn: 'root' })
export class WatchlistApi {
  private readonly http = inject(HttpClient);

  list(botId: () => string) {
    return httpResource<WatchItem[]>(() => address(botId()));
  }

  confirm(botId: string, itemId: string) {
    return this.http.post<void>(`${address(botId)}/${itemId}/confirm`, null);
  }
}
