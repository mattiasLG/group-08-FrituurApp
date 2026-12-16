using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace FrituurApp.Accounts.Infrastructure.Security;

/// <summary>
/// Gives the key that signs and checks the tokens. Without a configured key, Development gets a random key
/// (tokens stop working after a restart); every other environment refuses to start.
/// </summary>
public sealed class JwtSigningKeyProvider
{
    private const int MinKeyLength = 32;

    public SymmetricSecurityKey Key { get; }

    public JwtSigningKeyProvider(IOptions<JwtOptions> options, IHostEnvironment environment, ILogger<JwtSigningKeyProvider> logger)
    {
        string? configuredKey = options.Value.SigningKey;

        if (!string.IsNullOrWhiteSpace(configuredKey))
        {
            if (configuredKey.Length < MinKeyLength)
                throw new InvalidOperationException($"{JwtOptions.SectionName}:SigningKey needs at least {MinKeyLength} characters.");

            Key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuredKey));
            return;
        }

        if (!environment.IsDevelopment())
            throw new InvalidOperationException($"{JwtOptions.SectionName}:SigningKey is missing.");

        logger.LogWarning("No {Section}:SigningKey configured: using a random development key. Logins end when the app restarts.", JwtOptions.SectionName);
        Key = new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(64));
    }
}
