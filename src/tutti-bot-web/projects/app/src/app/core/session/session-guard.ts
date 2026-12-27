import { inject } from '@angular/core';
import { Router, type CanActivateFn } from '@angular/router';
import { Session } from './session';

export const sessionGuard: CanActivateFn = () =>
  inject(Session).signedIn() || inject(Router).createUrlTree(['/sign-in']);
