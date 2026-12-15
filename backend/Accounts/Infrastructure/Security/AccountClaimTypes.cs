namespace FrituurApp.Accounts.Infrastructure.Security;

/// <summary>The claim names inside the token (short JWT names, inbound claim mapping is turned off).</summary>
public static class AccountClaimTypes
{
    public const string Subject = "sub";
    public const string Email = "email";
    public const string Name = "name";
    public const string Role = "role";
}
