import { httpResource } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { type JobListing } from './job-listing';

@Injectable({ providedIn: 'root' })
export class JobsApi {
  list() {
    return httpResource<JobListing>(() => '/api/work');
  }
}
