import { type Routes, type UrlMatchResult, type UrlSegment } from '@angular/router';

/** One route for `/approvals` and `/approvals/:id`, so that choosing a request keeps the screen. */
function approvals(segments: UrlSegment[]): UrlMatchResult | null {
  if (segments[0]?.path !== 'approvals' || segments.length > 2) return null;
  return { consumed: segments, posParams: segments[1] ? { id: segments[1] } : {} };
}

export const approvalsRoutes: Routes = [
  {
    matcher: approvals,
    title: 'Approvals · Tutti Bot',
    loadComponent: () => import('./approvals-page/approvals-page').then((m) => m.ApprovalsPage),
  },
];
