using FrituurApp.Accounts.Application.Contracts.Ports;
using FrituurApp.Accounts.Domain.Accounts;
using FrituurApp.Accounts.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace FrituurApp.Accounts.Main.Modules.Security;

public static class AccountsSecurityModule
{
    public static IServiceCollection AddAccountsSecurityModule(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.AddSingleton<JwtSigningKeyProvider>();
        services.AddSingleton<IPasswordHasher, IdentityPasswordHasher>();
        services.AddSingleton<IAccessTokenIssuer, JwtAccessTokenIssuer>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();

        // Configured from DI, so the bearer check uses exactly the same key and settings as the issuer.
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>, JwtSigningKeyProvider>((bearer, jwt, signingKey) =>
            {
                bearer.MapInboundClaims = false;
                bearer.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Value.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Value.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = signingKey.Key,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromSeconds(30),
                    NameClaimType = AccountClaimTypes.Name,
                    RoleClaimType = AccountClaimTypes.Role
                };
            });

        services.AddAuthorizationBuilder()
            .AddPolicy(AccountPolicies.Customer, policy => policy.RequireRole(nameof(Role.Customer)))
            .AddPolicy(AccountPolicies.Admin, policy => policy.RequireRole(nameof(Role.Admin)))
            .AddPolicy(AccountPolicies.Kitchen, policy => policy.RequireRole(nameof(Role.Kitchen), nameof(Role.Admin)));

        return services;
    }
}
