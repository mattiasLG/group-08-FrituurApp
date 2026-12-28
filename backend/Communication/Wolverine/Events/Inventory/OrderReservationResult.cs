namespace FrituurApp.Communication.Wolverine.Events.Inventory;

public sealed record OrderReservationResult(
    Guid OrderID,
    bool IsSucceded
);