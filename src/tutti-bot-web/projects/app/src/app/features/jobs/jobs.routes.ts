import { type Routes } from '@angular/router';

export const jobsRoutes: Routes = [
  {
    path: 'jobs',
    title: 'Jobs · Tutti Bot',
    loadComponent: () => import('./jobs-page/jobs-page').then((m) => m.JobsPage),
  },
];
