import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { APP_ROLES } from './auth.config';
import { AuthService } from './auth.service';

/** Staff pages: without a login with the right role, go to the login page and come back afterwards. */
export const staffGuard: CanActivateFn = (_route, state) => {
  if (inject(AuthService).hasRole(APP_ROLES)) return true;
  return inject(Router).createUrlTree(['/login'], { queryParams: { returnUrl: state.url } });
};
