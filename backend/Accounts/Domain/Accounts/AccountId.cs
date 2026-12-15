using FrituurApp.Shared.Domain;

namespace FrituurApp.Accounts.Domain.Accounts;

public readonly record struct AccountId(Guid Value) : IEntityId;
