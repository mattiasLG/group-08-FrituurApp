namespace FrituurApp.Inventory.Infrastructure.Messaging.IntegrationEvents.Messages;

public sealed record OrderCreated(
    Guid OrderId,
    Guid CustomerId,
    IReadOnlyCollection<OrderItemDto> Items
);

public sealed record OrderItemDto(
    Guid ItemId,
    int Amount
);