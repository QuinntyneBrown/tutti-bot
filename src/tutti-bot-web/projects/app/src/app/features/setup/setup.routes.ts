import { type Routes } from '@angular/router';
import { sessionGuard } from '../../core/session/session-guard';

export const setupRoutes: Routes = [
  {
    path: 'setup',
    title: 'Set up · Tutti Bot',
    canActivate: [sessionGuard],
    loadComponent: () => import('./setup-page/setup-page').then((m) => m.SetupPage),
  },
];
