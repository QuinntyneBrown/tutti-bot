import { HttpClient, httpResource } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { type ApprovalLifetime } from './approval-lifetime';
import { type PolicyDecision } from './policy-decision';
import { type PolicyRule } from './policy-rule';

const LIFETIME = '/api/settings/approval-lifetime';
/** No bot stands for every bot. */
const address = (botId: string) =>
  botId ? `/api/bots/${encodeURIComponent(botId)}/policy` : '/api/policy';

@Injectable({ providedIn: 'root' })
export class PolicyApi {
  private readonly http = inject(HttpClient);

  of(botId: () => string) {
    return httpResource<PolicyRule[]>(() => address(botId()));
  }

  /** Only what is named changes. A null lets the bot follow the default again. */
  save(botId: string, decisions: Readonly<Record<string, PolicyDecision | null>>) {
    return this.http.put<PolicyRule[]>(address(botId), { decisions });
  }

  lifetime() {
    return httpResource<ApprovalLifetime>(() => LIFETIME);
  }

  saveLifetime(lifetime: ApprovalLifetime) {
    return this.http.put<ApprovalLifetime>(LIFETIME, lifetime);
  }
}
