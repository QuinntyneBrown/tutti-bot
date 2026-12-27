import { type Routes } from '@angular/router';

export const settingsRoutes: Routes = [
  {
    path: 'settings',
    title: 'Settings · Tutti Bot',
    loadComponent: () => import('./settings-page/settings-page').then((m) => m.SettingsPage),
  },
];
