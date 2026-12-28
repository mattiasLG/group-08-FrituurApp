namespace FrituurApp.Communication.Wolverine.Events.Inventory;

public sealed record OrderReservationResult(
    Guid OrderId,
    bool IsSucceeded
);