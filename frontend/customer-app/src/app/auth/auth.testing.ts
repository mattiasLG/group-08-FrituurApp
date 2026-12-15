import { Role } from './account';
import { AUTH_STORAGE_KEY } from './auth.service';

/** Tests only: stores a valid login, as if the user logged in before the app started. */
export function signInForTests(role: Role, displayName = 'Test user'): void {
  localStorage.setItem(
    AUTH_STORAGE_KEY,
    JSON.stringify({
      accessToken: 'test-token',
      expiresAtUtc: new Date(Date.now() + 60 * 60 * 1000).toISOString(),
      account: { id: 'test-id', email: 'test@frituur.test', displayName, role },
    }),
  );
}
