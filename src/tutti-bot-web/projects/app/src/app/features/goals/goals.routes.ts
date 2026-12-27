import { type Routes } from '@angular/router';

export const goalsRoutes: Routes = [
  {
    path: 'bots/:botId/goals',
    title: 'Goals · Tutti Bot',
    loadComponent: () => import('./goals-page/goals-page').then((m) => m.GoalsPage),
  },
];
