using FrituurApp.Shared.Domain;

namespace FrituurApp.Inventory.Domain.Items;

public readonly record struct ItemId(Guid Value) : IEntityId;
