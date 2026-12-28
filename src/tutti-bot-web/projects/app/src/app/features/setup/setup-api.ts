import { HttpClient, httpResource } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { type Observable } from 'rxjs';
import { type EngineConnection } from './engine-connection';
import { type EngineSettings } from './engine-settings';

@Injectable({ providedIn: 'root' })
export class SetupApi {
  private readonly http = inject(HttpClient);

  engine() {
    return httpResource<EngineSettings>(() => '/api/settings/engine');
  }

  /** The host keeps the address and token only when Tutti knows them. */
  connect(connection: EngineConnection): Observable<{ readonly clientName: string }> {
    return this.http.post<{ clientName: string }>('/api/settings/engine', connection);
  }
}
