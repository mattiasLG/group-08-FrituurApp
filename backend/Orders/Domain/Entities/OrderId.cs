using FrituurApp.Shared.Domain;
namespace FrituurApp.Orders.Domain.Entities;

public readonly record struct OrderId(Guid Value) : IEntityId;
