import { HttpClient, httpResource } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { type Limits } from './limits';
import { type LimitsFields } from './limits-fields';

const address = (botId: string) => `/api/bots/${encodeURIComponent(botId)}/limits`;

@Injectable({ providedIn: 'root' })
export class LimitsApi {
  private readonly http = inject(HttpClient);

  of(botId: () => string) {
    return httpResource<Limits>(() => address(botId()));
  }

  save(botId: string, limits: LimitsFields) {
    return this.http.put<Limits>(address(botId), limits);
  }
}
