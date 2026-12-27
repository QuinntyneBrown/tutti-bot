import { type Routes } from '@angular/router';

export const memoriesRoutes: Routes = [
  {
    path: 'memories',
    data: { section: 'memories' },
    loadComponent: () =>
      import('../../shared/bot-redirect/bot-redirect').then((m) => m.BotRedirect),
  },
  {
    path: 'bots/:botId/memories',
    title: 'Memories · Tutti Bot',
    loadComponent: () => import('./memories-page/memories-page').then((m) => m.MemoriesPage),
  },
];
