import { HttpClient, httpResource } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { type NewWatchItem } from './new-watch-item';
import { type WatchItem } from './watch-item';

const address = (botId: string) => `/api/bots/${encodeURIComponent(botId)}/watchlist`;

@Injectable({ providedIn: 'root' })
export class WatchlistApi {
  private readonly http = inject(HttpClient);

  list(botId: () => string) {
    return httpResource<WatchItem[]>(() => address(botId()));
  }

  /** Everything as typed; the host names each field it refuses. */
  add(botId: string, item: NewWatchItem) {
    return this.http.post<WatchItem>(address(botId), item);
  }

  /** Removes the item and its prices. */
  stop(botId: string, itemId: string) {
    return this.http.delete<void>(`${address(botId)}/${itemId}`);
  }

  confirm(botId: string, itemId: string) {
    return this.http.post<void>(`${address(botId)}/${itemId}/confirm`, null);
  }
}
