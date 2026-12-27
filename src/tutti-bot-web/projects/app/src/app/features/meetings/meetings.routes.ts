import { type Routes } from '@angular/router';

export const meetingsRoutes: Routes = [
  {
    path: 'meetings',
    title: 'Meetings · Tutti Bot',
    loadComponent: () => import('./meetings-page/meetings-page').then((m) => m.MeetingsPage),
  },
  {
    path: 'meetings/:id',
    title: 'Meeting · Tutti Bot',
    loadComponent: () => import('./meeting-page/meeting-page').then((m) => m.MeetingPage),
  },
];
