import { type Routes } from '@angular/router';

export const botsRoutes: Routes = [
  {
    path: 'bots',
    title: 'Bots · Tutti Bot',
    loadComponent: () => import('./bots-page/bots-page').then((m) => m.BotsPage),
  },
];
