using FrituurApp.Shared.Domain;

namespace FrituurApp.Orders.Domain.Orders;

public readonly record struct OrderId(Guid Value) : IEntityId;
