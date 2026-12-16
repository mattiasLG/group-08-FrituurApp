using FrituurApp.Accounts.Application.Contracts.Ports;
using Microsoft.AspNetCore.Identity;

namespace FrituurApp.Accounts.Infrastructure.Security;

/// <summary>Uses the ASP.NET Core Identity hasher (PBKDF2 with salt; versioned, so it can be upgraded).</summary>
public sealed class IdentityPasswordHasher : IPasswordHasher
{
    private static readonly object User = new();
    private readonly PasswordHasher<object> _hasher = new();

    public string Hash(string password)
    {
        return _hasher.HashPassword(User, password);
    }

    public PasswordCheck Verify(string passwordHash, string password)
    {
        return _hasher.VerifyHashedPassword(User, passwordHash, password) switch
        {
            PasswordVerificationResult.Success => PasswordCheck.Success,
            PasswordVerificationResult.SuccessRehashNeeded => PasswordCheck.SuccessRehashNeeded,
            _ => PasswordCheck.Failed
        };
    }
}
