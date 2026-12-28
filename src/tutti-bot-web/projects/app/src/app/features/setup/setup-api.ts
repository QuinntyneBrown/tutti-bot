import { HttpClient, httpResource } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { type Observable } from 'rxjs';
import { type EngineConnection } from './engine-connection';
import { type EngineSettings } from './engine-settings';
import { type Profile } from '../../shared/profiles/profile';

@Injectable({ providedIn: 'root' })
export class SetupApi {
  private readonly http = inject(HttpClient);

  engine() {
    return httpResource<EngineSettings>(() => '/api/settings/engine');
  }

  profiles() {
    return httpResource<Profile[]>(() => '/api/settings/profiles');
  }

  /** Records that the owner knows what leaves the computer. */
  acknowledge(): Observable<unknown> {
    return this.http.post('/api/settings/data/acknowledgement', null);
  }

  /** The host keeps the address and token only when Tutti knows them. */
  connect(connection: EngineConnection): Observable<{ readonly clientName: string }> {
    return this.http.post<{ clientName: string }>('/api/settings/engine', connection);
  }
}
