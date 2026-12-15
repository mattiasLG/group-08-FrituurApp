namespace FrituurApp.Accounts.Application.Contracts.Data;

public sealed record AccountData(Guid Id, string Email, string DisplayName, string Role);
