import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { AUTH_API } from './auth.config';
import { AuthService } from './auth.service';

/**
 * Sends the access token with every request to our backend (never to other sites)
 * and logs out when the backend no longer accepts the token.
 */
export const authInterceptor: HttpInterceptorFn = (request, next) => {
  if (!request.url.startsWith(AUTH_API.apiOrigin)) return next(request);

  const auth = inject(AuthService);
  const token = auth.accessToken();
  const sent = token
    ? request.clone({ setHeaders: { Authorization: `Bearer ${token}` } })
    : request;

  return next(sent).pipe(
    catchError((error: unknown) => {
      if (token && error instanceof HttpErrorResponse && error.status === 401) auth.logout();
      return throwError(() => error);
    }),
  );
};
