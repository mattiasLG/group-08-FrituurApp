/** Roles as the backend (Accounts) sends them. */
export type Role = 'Customer' | 'Admin' | 'Kitchen';

export interface Account {
  id: string;
  email: string;
  displayName: string;
  role: Role;
}

/** Response of POST /api/accounts/login and /register. */
export interface AuthSession {
  accessToken: string;
  expiresAtUtc: string;
  account: Account;
}
