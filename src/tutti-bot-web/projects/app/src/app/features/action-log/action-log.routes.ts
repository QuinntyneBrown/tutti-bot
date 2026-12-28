import { type Routes, type UrlMatchResult, type UrlSegment } from '@angular/router';

/** One route for `/log` and `/log/:id`, so that opening an entry keeps the filters and the page. */
function log(segments: UrlSegment[]): UrlMatchResult | null {
  if (segments[0]?.path !== 'log' || segments.length > 2) return null;
  return { consumed: segments, posParams: segments[1] ? { id: segments[1] } : {} };
}

export const actionLogRoutes: Routes = [
  {
    matcher: log,
    title: 'Action log · Tutti Bot',
    loadComponent: () => import('./action-log-page/action-log-page').then((m) => m.ActionLogPage),
  },
];
