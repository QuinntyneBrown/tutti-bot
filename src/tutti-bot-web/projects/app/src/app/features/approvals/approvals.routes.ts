import { type Routes } from '@angular/router';

export const approvalsRoutes: Routes = [
  {
    path: 'approvals',
    title: 'Approvals · Tutti Bot',
    loadComponent: () => import('./approvals-page/approvals-page').then((m) => m.ApprovalsPage),
  },
  {
    path: 'approvals/:id',
    title: 'Approvals · Tutti Bot',
    loadComponent: () => import('./approvals-page/approvals-page').then((m) => m.ApprovalsPage),
  },
];
