import { type Routes } from '@angular/router';

export const notFoundRoutes: Routes = [
  {
    path: '**',
    title: 'Page not found · Tutti Bot',
    loadComponent: () => import('./not-found-page/not-found-page').then((m) => m.NotFoundPage),
  },
];
