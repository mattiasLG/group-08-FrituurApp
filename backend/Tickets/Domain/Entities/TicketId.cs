using FrituurApp.Shared.Domain;
namespace FrituurApp.Tickets.Domain.Entities;

public readonly record struct TicketId(Guid Value) : IEntityId;
