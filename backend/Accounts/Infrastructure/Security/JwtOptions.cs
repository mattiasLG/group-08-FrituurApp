namespace FrituurApp.Accounts.Infrastructure.Security;

/// <summary>The 'Accounts:Jwt' configuration section.</summary>
public sealed class JwtOptions
{
    public const string SectionName = "Accounts:Jwt";

    public string Issuer { get; set; } = "FrituurApp";
    public string Audience { get; set; } = "FrituurApp.Apps";

    /// <summary>At least 32 characters. Keep it in user secrets or an environment variable, never in git.</summary>
    public string? SigningKey { get; set; }

    public int LifetimeMinutes { get; set; } = 120;
}
