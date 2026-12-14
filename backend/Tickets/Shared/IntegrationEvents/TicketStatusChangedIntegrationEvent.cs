namespace FrituurApp.Tickets.Shared.IntegrationEvents;

/// <summary>
/// Outbound contract of the kitchen: a ticket moved to a new status (Preparing or Done).
/// Published on the Wolverine message bus so other bounded contexts (e.g. Orders) can follow the order.
/// </summary>
public sealed record TicketStatusChangedIntegrationEvent(
    Guid EventId,
    Guid TicketId,
    Guid OrderId,
    string Status,
    int Version,
    DateTime OccurredAtUtc
);
