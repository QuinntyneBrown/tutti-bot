import { inject } from '@angular/core';
import { Router, type CanActivateFn } from '@angular/router';
import { safeReturnUrl } from './return-url';
import { Session } from './session';

export const sessionGuard: CanActivateFn = (_route, state) => {
  if (inject(Session).signedIn()) return true;
  const returnUrl = safeReturnUrl(state.url);
  return inject(Router).createUrlTree(
    ['/sign-in'],
    returnUrl ? { queryParams: { returnUrl } } : undefined,
  );
};
