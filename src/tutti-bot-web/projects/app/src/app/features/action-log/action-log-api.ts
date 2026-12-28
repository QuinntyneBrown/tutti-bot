import { httpResource } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { type ActionEntry } from './action-entry';
import { type ActionFilter } from './action-filter';
import { type ActionListing } from './action-listing';

@Injectable({ providedIn: 'root' })
export class ActionLogApi {
  /** The entries that match, the last ended first. */
  list(filter: () => ActionFilter, page: () => number) {
    return httpResource<ActionListing>(() => {
      const wanted = Object.entries(filter()).filter(([, value]) => value !== '');
      return { url: '/api/log', params: { ...Object.fromEntries(wanted), page: page() } };
    });
  }

  /** One entry in full. It never changes. */
  one(id: () => string | undefined) {
    return httpResource<ActionEntry>(() =>
      id() ? `/api/log/${encodeURIComponent(id()!)}` : undefined,
    );
  }
}
