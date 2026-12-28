import { type Routes, type UrlMatchResult, type UrlSegment } from '@angular/router';

/** One route for `/jobs` and `/jobs/:id`, so that opening a job keeps the list. */
function jobs(segments: UrlSegment[]): UrlMatchResult | null {
  if (segments[0]?.path !== 'jobs' || segments.length > 2) return null;
  return { consumed: segments, posParams: segments[1] ? { id: segments[1] } : {} };
}

export const jobsRoutes: Routes = [
  {
    matcher: jobs,
    title: 'Jobs · Tutti Bot',
    loadComponent: () => import('./jobs-page/jobs-page').then((m) => m.JobsPage),
  },
];
