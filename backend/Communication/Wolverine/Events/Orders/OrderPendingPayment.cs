namespace FrituurApp.Communication.Wolverine.Events.Orders;

public sealed record OrderPendingPayment(
    Guid OrderId,
    decimal TotalAmount
);