using FrituurApp.Shared.Domain;

namespace FrituurApp.Tickets.Domain.Tickets;

public readonly record struct TicketId(Guid Value) : IEntityId;
