import { HttpClient, httpResource } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { type JobDetail } from './job-detail';
import { type JobListing } from './job-listing';

@Injectable({ providedIn: 'root' })
export class JobsApi {
  private readonly http = inject(HttpClient);

  list() {
    return httpResource<JobListing>(() => '/api/work');
  }

  /** Reads nothing while there is no `id`. */
  one(id: () => string | undefined) {
    return httpResource<JobDetail>(() =>
      id() ? `/api/work/${encodeURIComponent(id()!)}` : undefined,
    );
  }

  /** Asks Tutti to stop the job. Its state changes once Tutti says so. */
  cancel(id: string) {
    return this.http.post(`/api/work/${encodeURIComponent(id)}/cancel`, null);
  }

  /** Queues a fresh request for an uncertain send after owner confirmation. */
  resend(id: string) {
    return this.http.post<{ readonly id: string }>(`/api/work/${encodeURIComponent(id)}/resend`, null);
  }

  /** Cancels an uncertain send without resending it. */
  abandon(id: string) {
    return this.http.post(`/api/work/${encodeURIComponent(id)}/abandon`, null);
  }
}
