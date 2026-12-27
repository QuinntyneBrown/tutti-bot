import { type Routes } from '@angular/router';

export const policyRoutes: Routes = [
  {
    path: 'policy',
    title: 'Policy · Tutti Bot',
    loadComponent: () => import('./policy-page/policy-page').then((m) => m.PolicyPage),
  },
];
