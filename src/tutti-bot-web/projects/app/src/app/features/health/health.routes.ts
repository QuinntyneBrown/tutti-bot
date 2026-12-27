import { type Routes } from '@angular/router';

export const healthRoutes: Routes = [
  {
    path: 'health',
    title: 'Health · Tutti Bot',
    loadComponent: () => import('./health-page/health-page').then((m) => m.HealthPage),
  },
];
