import { httpResource } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { type JobDetail } from './job-detail';
import { type JobListing } from './job-listing';

@Injectable({ providedIn: 'root' })
export class JobsApi {
  list() {
    return httpResource<JobListing>(() => '/api/work');
  }

  /** Reads nothing while there is no `id`. */
  one(id: () => string | undefined) {
    return httpResource<JobDetail>(() =>
      id() ? `/api/work/${encodeURIComponent(id()!)}` : undefined,
    );
  }
}
