import { type Routes } from '@angular/router';

export const watchlistRoutes: Routes = [
  {
    path: 'watchlist',
    data: { section: 'watchlist' },
    loadComponent: () =>
      import('../../shared/bot-redirect/bot-redirect').then((m) => m.BotRedirect),
  },
  {
    path: 'bots/:botId/watchlist',
    title: 'Watchlist · Tutti Bot',
    loadComponent: () => import('./watchlist-page/watchlist-page').then((m) => m.WatchlistPage),
  },
];
