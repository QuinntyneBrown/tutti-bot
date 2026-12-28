import { HttpClient, httpResource } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';

interface FolderPathsView {
  readonly paths: readonly string[];
}

const address = (botId: string) => `/api/bots/${encodeURIComponent(botId)}/folders`;

@Injectable({ providedIn: 'root' })
export class FoldersApi {
  private readonly http = inject(HttpClient);

  of(botId: () => string) {
    return httpResource<FolderPathsView>(() => address(botId()));
  }

  save(botId: string, paths: readonly string[]) {
    return this.http.put<FolderPathsView>(address(botId), { paths });
  }

  /** The path as the host would keep it, or a refusal that says why not. */
  check(path: string) {
    return this.http.post<{ readonly path: string }>('/api/folders/check', { path });
  }
}
