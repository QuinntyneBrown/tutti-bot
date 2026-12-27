import { type Routes } from '@angular/router';

export const recordsRoutes: Routes = [
  { path: 'records', pathMatch: 'full', redirectTo: 'records/contacts' },
  {
    path: 'records/:kind',
    title: 'Shared records · Tutti Bot',
    loadComponent: () => import('./records-page/records-page').then((m) => m.RecordsPage),
  },
];
