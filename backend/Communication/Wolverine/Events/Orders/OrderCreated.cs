namespace FrituurApp.Communication.Wolverine.Events.Orders;

public sealed record OrderCreated(
    Guid OrderId,
    IReadOnlyCollection<OrderItemDto> Items
);

public sealed record OrderItemDto(
    Guid ItemId,
    int Amount
);