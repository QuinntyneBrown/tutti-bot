import { type Routes } from '@angular/router';

export const chatRoutes: Routes = [
  {
    path: 'chat',
    title: 'Chat · Tutti Bot',
    data: { section: 'chat' },
    loadComponent: () =>
      import('../../shared/bot-redirect/bot-redirect').then((m) => m.BotRedirect),
  },
  {
    path: 'bots/:botId/chat',
    title: 'Chat · Tutti Bot',
    loadComponent: () => import('./chat-page/chat-page').then((m) => m.ChatPage),
  },
];
