import { type Routes } from '@angular/router';

export const botProfileRoutes: Routes = [
  {
    path: 'bots/:botId/profile',
    title: 'Bot profile · Tutti Bot',
    loadComponent: () =>
      import('./bot-profile-page/bot-profile-page').then((m) => m.BotProfilePage),
  },
];
