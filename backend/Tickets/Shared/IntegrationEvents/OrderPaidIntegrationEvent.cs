namespace FrituurApp.Tickets.Shared.IntegrationEvents;

/// <summary>
/// Inbound contract of the kitchen: a paid order that must be prepared.
/// The sender (the payment flow) publishes it on the Wolverine message bus; the kitchen turns it into a ticket.
/// </summary>
public sealed record OrderPaidIntegrationEvent(
    Guid EventId,
    Guid OrderId,
    Guid PaymentId,
    int OrderNumber,
    IReadOnlyList<OrderPaidItem> Items,
    DateTime OccurredAtUtc
);
