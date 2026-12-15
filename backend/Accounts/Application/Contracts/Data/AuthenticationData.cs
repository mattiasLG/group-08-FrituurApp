namespace FrituurApp.Accounts.Application.Contracts.Data;

/// <summary>What the apps get back after registering or logging in.</summary>
public sealed record AuthenticationData(string AccessToken, DateTime ExpiresAtUtc, AccountData Account);
