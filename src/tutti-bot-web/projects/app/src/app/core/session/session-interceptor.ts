import { HttpErrorResponse, type HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { safeReturnUrl } from './return-url';
import { Session } from './session';
import { SESSION_HEADER } from './session-header';

export const sessionInterceptor: HttpInterceptorFn = (request, next) => {
  if (!request.url.startsWith('/api/')) return next(request);
  const session = inject(Session);
  const router = inject(Router);
  const token = session.token();
  const signed = token ? request.clone({ setHeaders: { [SESSION_HEADER]: token } }) : request;
  return next(signed).pipe(
    catchError((error: unknown) => {
      if (error instanceof HttpErrorResponse && error.status === 401) {
        session.end();
        const returnUrl = safeReturnUrl(router.url);
        void router.navigate(
          ['/sign-in'],
          returnUrl ? { fragment: 'expired', queryParams: { returnUrl } } : { fragment: 'expired' },
        );
      }
      // Another page's origin or a wrong address; the session itself is still good.
      if (error instanceof HttpErrorResponse && error.status === 403) {
        void router.navigate(['/sign-in'], { fragment: 'refused' });
      }
      return throwError(() => error);
    }),
  );
};
