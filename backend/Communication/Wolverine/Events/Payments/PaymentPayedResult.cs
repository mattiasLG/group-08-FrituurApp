namespace FrituurApp.Communication.Wolverine.Events.Payments;

public sealed record PaymentPayedResult(
    Guid OrderId,
    bool IsSucceeded
);