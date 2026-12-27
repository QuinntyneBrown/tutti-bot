import { type Routes } from '@angular/router';

export const limitsRoutes: Routes = [
  {
    path: 'bots/:botId/limits',
    title: 'Limits · Tutti Bot',
    loadComponent: () => import('./limits-page/limits-page').then((m) => m.LimitsPage),
  },
];
