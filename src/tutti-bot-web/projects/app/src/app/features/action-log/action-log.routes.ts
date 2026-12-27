import { type Routes } from '@angular/router';

export const actionLogRoutes: Routes = [
  {
    path: 'log',
    title: 'Action log · Tutti Bot',
    loadComponent: () => import('./action-log-page/action-log-page').then((m) => m.ActionLogPage),
  },
];
