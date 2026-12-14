using FrituurApp.Tickets.Shared.IntegrationEvents;

namespace FrituurApp.Backend.Tests.TestDoubles;

internal static class TestOrderPaidMessages
{
    public static OrderPaidIntegrationEvent Create() => new(
        EventId: Guid.NewGuid(),
        OrderId: Guid.NewGuid(),
        PaymentId: Guid.NewGuid(),
        OrderNumber: 42,
        Items:
        [
            new OrderPaidItem(1, Guid.NewGuid(), "Frieten", "Fries", 2, "large", ["Mayonaise"], [], null),
            new OrderPaidItem(2, Guid.NewGuid(), "Bicky burger", null, 1, null, [], ["Uitjes"], "Goed gebakken")
        ],
        OccurredAtUtc: DateTime.UtcNow);
}
