namespace FrituurApp.Tickets.Shared.IntegrationEvents;

public sealed record TicketStatusChangedIntegrationEvent(
    Guid EventId,
    Guid TicketId,
    Guid OrderId,
    string Status,
    int Version,
    DateTime OccurredAtUtc
);
