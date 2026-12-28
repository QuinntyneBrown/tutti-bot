import { httpResource } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { type MemoryListing } from './memory-listing';

const address = (botId: string) => `/api/bots/${encodeURIComponent(botId)}/memories`;

@Injectable({ providedIn: 'root' })
export class MemoriesApi {
  list(botId: () => string, page: () => number) {
    return httpResource<MemoryListing>(() => `${address(botId())}?page=${page()}`);
  }
}
