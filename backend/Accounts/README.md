# Accounts

Registration and login for customers and staff (Admin, Kitchen), with JWT bearer tokens.

## Endpoints

| Method | Url | Who | Result |
| --- | --- | --- | --- |
| POST | `/api/accounts/register` | anyone | `201` + token; creates a **customer** account |
| POST | `/api/accounts/login` | anyone | `200` + token |
| GET | `/api/accounts/me` | logged in | `200` with the account |

Register and login return:

```json
{ "accessToken": "…", "expiresAtUtc": "…", "account": { "id": "…", "email": "…", "displayName": "…", "role": "Customer" } }
```

The apps send the token as `Authorization: Bearer <accessToken>`.

Errors (via the shared `GlobalExceptionHandler`): e-mail already used → `409`, password too short (< 8) → `422`,
invalid e-mail → `400`, wrong e-mail or password → `401` (same message for both).

## Roles and policies

Staff cannot register themselves. Protect an endpoint with one of the `AccountPolicies`:

```csharp
group.MapPost("/{id:guid}/open", OpenTicketController.Invoke).RequireAuthorization(AccountPolicies.Kitchen);
```

`Kitchen` allows Kitchen and Admin, `Admin` only Admin, `Customer` only customers.

## Configuration (user secrets, never in git)

```bash
cd backend/Main
dotnet user-secrets set "Accounts:Jwt:SigningKey" "<at least 32 random characters>"
dotnet user-secrets set "Accounts:Staff:0:Email" "admin@frituur.local"
dotnet user-secrets set "Accounts:Staff:0:DisplayName" "Beheerder"
dotnet user-secrets set "Accounts:Staff:0:Password" "<password>"
dotnet user-secrets set "Accounts:Staff:0:Role" "Admin"
dotnet user-secrets set "Accounts:Staff:1:Email" "keuken@frituur.local"
dotnet user-secrets set "Accounts:Staff:1:DisplayName" "Keuken"
dotnet user-secrets set "Accounts:Staff:1:Password" "<password>"
dotnet user-secrets set "Accounts:Staff:1:Role" "Kitchen"
```

- Without a signing key, Development uses a random key (everyone is logged out after a restart);
  other environments refuse to start.
- In Development the `accounts` schema is migrated and the staff accounts are created at startup.
