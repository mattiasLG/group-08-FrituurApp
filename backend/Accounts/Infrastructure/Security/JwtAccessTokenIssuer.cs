using System.Security.Claims;
using FrituurApp.Accounts.Application.Contracts.Data;
using FrituurApp.Accounts.Application.Contracts.Ports;
using FrituurApp.Accounts.Domain.Accounts;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace FrituurApp.Accounts.Infrastructure.Security;

public sealed class JwtAccessTokenIssuer(
    IOptions<JwtOptions> options,
    JwtSigningKeyProvider signingKey,
    TimeProvider timeProvider
) : IAccessTokenIssuer
{
    private readonly JsonWebTokenHandler _handler = new();

    public AccessTokenData Issue(Account account)
    {
        DateTime now = timeProvider.GetUtcNow().UtcDateTime;
        DateTime expiresAtUtc = now.AddMinutes(options.Value.LifetimeMinutes);

        string token = _handler.CreateToken(new SecurityTokenDescriptor
        {
            Issuer = options.Value.Issuer,
            Audience = options.Value.Audience,
            IssuedAt = now,
            NotBefore = now,
            Expires = expiresAtUtc,
            Subject = new ClaimsIdentity(
            [
                new Claim(AccountClaimTypes.Subject, account.Id.Value.ToString()),
                new Claim(AccountClaimTypes.Email, account.Email.Value),
                new Claim(AccountClaimTypes.Name, account.DisplayName),
                new Claim(AccountClaimTypes.Role, account.Role.ToString())
            ]),
            SigningCredentials = new SigningCredentials(signingKey.Key, SecurityAlgorithms.HmacSha256)
        });

        return new AccessTokenData(token, expiresAtUtc);
    }
}
