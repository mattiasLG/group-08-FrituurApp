import { Role } from './account';

export const AUTH_API = {
  /** Only requests to this origin get the access token. */
  apiOrigin: 'http://localhost:8000',
  baseUrl: 'http://localhost:8000/api/accounts',
};

/** Roles that may use this app. Empty: everyone, logging in is optional (customer app). */
export const APP_ROLES: readonly Role[] = [];
