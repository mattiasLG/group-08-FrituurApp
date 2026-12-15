import { HttpClient } from '@angular/common/http';
import { DOCUMENT, DestroyRef, Injectable, computed, inject, signal } from '@angular/core';
import { Observable, map, tap } from 'rxjs';
import { Account, AuthSession, Role } from './account';
import { AUTH_API } from './auth.config';

/** localStorage key: the login survives a reload and is shared by the tabs of this app. */
export const AUTH_STORAGE_KEY = 'frituur-auth';

/** The longest delay setTimeout accepts (about 24.8 days). */
const MAX_TIMEOUT_MS = 2_147_483_647;

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly storage = inject(DOCUMENT).defaultView?.localStorage;
  private readonly current = signal<AuthSession | null>(this.readStoredSession());
  private expiryTimer?: ReturnType<typeof setTimeout>;

  readonly session = this.current.asReadonly();
  readonly account = computed<Account | null>(() => this.current()?.account ?? null);
  readonly isLoggedIn = computed(() => this.current() !== null);

  constructor() {
    this.scheduleExpiry();
    inject(DestroyRef).onDestroy(() => clearTimeout(this.expiryTimer));
  }

  /** The token for the backend, or null when nobody is logged in or the token expired. */
  accessToken(): string | null {
    const session = this.current();
    if (!session) return null;
    if (isExpired(session)) {
      this.logout();
      return null;
    }
    return session.accessToken;
  }

  /** True when someone is logged in with one of the roles (or any role when the list is empty). */
  hasRole(roles: readonly Role[]): boolean {
    const account = this.account();
    return account !== null && (roles.length === 0 || roles.includes(account.role));
  }

  login(email: string, password: string): Observable<Account> {
    return this.http.post<AuthSession>(`${AUTH_API.baseUrl}/login`, { email, password }).pipe(
      tap((session) => this.start(session)),
      map((session) => session.account),
    );
  }

  /** Creates a customer account and logs in right away. */
  register(displayName: string, email: string, password: string): Observable<Account> {
    return this.http
      .post<AuthSession>(`${AUTH_API.baseUrl}/register`, { displayName, email, password })
      .pipe(
        tap((session) => this.start(session)),
        map((session) => session.account),
      );
  }

  logout(): void {
    clearTimeout(this.expiryTimer);
    this.current.set(null);
    try {
      this.storage?.removeItem(AUTH_STORAGE_KEY);
    } catch {
      // Storage can be blocked; the session is gone from memory anyway.
    }
  }

  private start(session: AuthSession): void {
    this.current.set(session);
    try {
      this.storage?.setItem(AUTH_STORAGE_KEY, JSON.stringify(session));
    } catch {
      // Not critical: the login still works, it just is not remembered after a reload.
    }
    this.scheduleExpiry();
  }

  /** Logs out by itself when the token expires, so the screen never shows a stale login. */
  private scheduleExpiry(): void {
    clearTimeout(this.expiryTimer);
    const session = this.current();
    if (!session) return;
    const remaining = Date.parse(session.expiresAtUtc) - Date.now();
    this.expiryTimer = setTimeout(
      () => this.logout(),
      Math.min(Math.max(remaining, 0), MAX_TIMEOUT_MS),
    );
  }

  private readStoredSession(): AuthSession | null {
    try {
      const stored = this.storage?.getItem(AUTH_STORAGE_KEY);
      if (!stored) return null;
      const session = JSON.parse(stored) as Partial<AuthSession>;
      const valid =
        typeof session.accessToken === 'string' &&
        typeof session.expiresAtUtc === 'string' &&
        typeof session.account?.displayName === 'string' &&
        typeof session.account?.role === 'string';
      if (!valid || isExpired(session as AuthSession)) {
        this.storage?.removeItem(AUTH_STORAGE_KEY);
        return null;
      }
      return session as AuthSession;
    } catch {
      return null;
    }
  }
}

function isExpired(session: AuthSession): boolean {
  const expiresAt = Date.parse(session.expiresAtUtc);
  return Number.isNaN(expiresAt) || expiresAt <= Date.now();
}
