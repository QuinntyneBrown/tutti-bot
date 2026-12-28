import { HttpClient, httpResource } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';

/** Local times as "08:00", in order of the day. */
interface ResearchTimesView {
  readonly times: readonly string[];
}

const address = (botId: string) => `/api/bots/${encodeURIComponent(botId)}/research-times`;

@Injectable({ providedIn: 'root' })
export class ResearchTimesApi {
  private readonly http = inject(HttpClient);

  of(botId: () => string) {
    return httpResource<ResearchTimesView>(() => address(botId()));
  }

  save(botId: string, times: readonly string[]) {
    return this.http.put<ResearchTimesView>(address(botId), { times });
  }
}
