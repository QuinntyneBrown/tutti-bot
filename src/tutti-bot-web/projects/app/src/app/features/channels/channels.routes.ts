import { type Routes } from '@angular/router';

export const channelsRoutes: Routes = [
  {
    path: 'channels',
    title: 'Channels · Tutti Bot',
    loadComponent: () => import('./channels-page/channels-page').then((m) => m.ChannelsPage),
  },
];
