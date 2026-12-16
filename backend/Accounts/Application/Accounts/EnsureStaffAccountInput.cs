namespace FrituurApp.Accounts.Application.Accounts;

public sealed record EnsureStaffAccountInput(string Email, string DisplayName, string Password, string Role);
