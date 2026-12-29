import { HttpClient, httpResource } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { type Profile } from '../../shared/profiles/profile';
import { type Settings } from './settings';

@Injectable({ providedIn: 'root' })
export class SettingsApi {
  private readonly http = inject(HttpClient);

  settings() {
    return httpResource<Settings>(() => '/api/settings');
  }

  defaultBot() {
    return httpResource<{ readonly botId: string | null }>(() => '/api/settings/default-bot');
  }

  saveDefaultBot(botId: string) {
    return this.http.put<void>('/api/settings/default-bot', { botId });
  }

  profiles() {
    return httpResource<Profile[]>(() => '/api/settings/profiles');
  }

  /** Checks a new Tutti client token and saves it when accepted. */
  replaceEngineToken(address: string, token: string) {
    return this.http.post<{ readonly address: string; readonly clientName: string }>(
      '/api/settings/engine',
      { address, token },
    );
  }

  /** Records the checks that held with a CLI. */
  recordContainment(cli: string, held: readonly string[]) {
    const checks = Object.fromEntries(held.map((check) => [check, true]));
    return this.http.post<void>('/api/settings/containment', { cli, ...checks });
  }
}
