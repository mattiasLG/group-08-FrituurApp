namespace FrituurApp.Accounts.Infrastructure.Persistence.EntityFramework.Seeders;

/// <summary>One entry of the 'Accounts:Staff' configuration list (keep passwords in user secrets).</summary>
public sealed class StaffAccountOptions
{
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}
