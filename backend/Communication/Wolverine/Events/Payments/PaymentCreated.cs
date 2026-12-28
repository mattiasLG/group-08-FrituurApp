namespace FrituurApp.Communication.Wolverine.Events.Payments;

public sealed record PaymentCreated(
    Guid OrderId
);