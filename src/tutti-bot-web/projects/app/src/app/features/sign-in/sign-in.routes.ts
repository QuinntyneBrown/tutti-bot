import { type Routes } from '@angular/router';

export const signInRoutes: Routes = [
  {
    path: 'sign-in',
    title: 'Sign in · Tutti Bot',
    loadComponent: () => import('./sign-in-page/sign-in-page').then((m) => m.SignInPage),
  },
];
