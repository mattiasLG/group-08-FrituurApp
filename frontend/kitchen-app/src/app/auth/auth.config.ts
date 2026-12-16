import { Role } from './account';

export const AUTH_API = {
  /** Only requests to this origin get the access token. */
  apiOrigin: 'http://localhost:8000',
  baseUrl: 'http://localhost:8000/api/accounts',
};

/** Roles that may use this app: only kitchen staff and administrators. */
export const APP_ROLES: readonly Role[] = ['Kitchen', 'Admin'];
