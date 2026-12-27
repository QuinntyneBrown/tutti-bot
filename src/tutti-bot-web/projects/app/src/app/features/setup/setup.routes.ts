import { type Routes } from '@angular/router';

export const setupRoutes: Routes = [
  {
    path: 'setup',
    title: 'Set up · Tutti Bot',
    loadComponent: () => import('./setup-page/setup-page').then((m) => m.SetupPage),
  },
];
