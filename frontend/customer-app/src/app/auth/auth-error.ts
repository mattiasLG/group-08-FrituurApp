import { HttpErrorResponse } from '@angular/common/http';

/** Translation key for a failed login or registration (see Accounts in the backend). */
export function authErrorKey(error: unknown): string {
  if (!(error instanceof HttpErrorResponse)) return 'error.network';
  switch (error.status) {
    case 401:
      return 'error.loginFailed';
    case 409:
      return 'error.emailTaken';
    case 422:
      return 'error.passwordTooShort';
    case 400:
      return 'error.invalidEmail';
    default:
      return 'error.network';
  }
}
