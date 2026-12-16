using FrituurApp.Accounts.Application.Contracts.Data;
using FrituurApp.Accounts.Domain.Accounts;

namespace FrituurApp.Accounts.Application.Contracts.Ports;

public interface IAccessTokenIssuer
{
    AccessTokenData Issue(Account account);
}
