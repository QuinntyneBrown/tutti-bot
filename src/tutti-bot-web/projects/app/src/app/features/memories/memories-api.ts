import { HttpClient, httpResource } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { type Memory } from './memory';
import { type MemoryListing } from './memory-listing';

const address = (botId: string) => `/api/bots/${encodeURIComponent(botId)}/memories`;

@Injectable({ providedIn: 'root' })
export class MemoriesApi {
  private readonly http = inject(HttpClient);

  list(botId: () => string, page: () => number) {
    return httpResource<MemoryListing>(() => `${address(botId())}?page=${page()}`);
  }

  /** Puts the owner's words in place of the bot's. */
  correct(botId: string, memoryId: string, text: string) {
    return this.http.put<Memory>(`${address(botId)}/${memoryId}`, { text });
  }

  /** Erases it for good. */
  delete(botId: string, memoryId: string) {
    return this.http.delete<void>(`${address(botId)}/${memoryId}`);
  }
}
