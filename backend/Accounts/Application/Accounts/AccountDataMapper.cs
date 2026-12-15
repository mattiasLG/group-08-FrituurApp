using FrituurApp.Accounts.Application.Contracts.Data;
using FrituurApp.Accounts.Domain.Accounts;

namespace FrituurApp.Accounts.Application.Accounts;

public static class AccountDataMapper
{
    public static AccountData ToData(this Account account)
    {
        return new AccountData(account.Id.Value, account.Email.Value, account.DisplayName, account.Role.ToString());
    }

    public static AuthenticationData ToAuthenticationData(this Account account, AccessTokenData token)
    {
        return new AuthenticationData(token.AccessToken, token.ExpiresAtUtc, account.ToData());
    }
}
