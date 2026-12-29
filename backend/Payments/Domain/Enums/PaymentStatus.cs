using FrituurApp.Payments.Domain.Payments.DomainExceptions;
using FrituurApp.Shared.Domain;

namespace FrituurApp.Payments.Domain.Enums;

public enum PaymentStatusState
{
    Pending = 1,
    Processing = 2,
    Failed = 3,
    Successful = 4
}

public sealed record PaymentStatus : ValueObject
{
    public PaymentStatusState State { get; }

    private PaymentStatus(PaymentStatusState state)
    {
        State = state;
    }

    public static PaymentStatus New(string status)
    {
        return status switch
        {
            nameof(PaymentStatusState.Pending) => Pending(),
            nameof(PaymentStatusState.Processing) => Processing(),
            nameof(PaymentStatusState.Failed) => Failed(),
            nameof(PaymentStatusState.Successful) => Successful(),
            _ => throw new InvalidPaymentStatusException(status)
        };
    }

    public static PaymentStatus New(PaymentStatusState status)
    {
        return status switch
        {
            PaymentStatusState.Pending => Pending(),
            PaymentStatusState.Processing => Processing(),
            PaymentStatusState.Failed => Failed(),
            PaymentStatusState.Successful => Successful(),
            _ => throw new InvalidPaymentStatusException(status.ToString())
        };
    }

    public static PaymentStatus Pending() =>
        new(PaymentStatusState.Pending);

    public static PaymentStatus Processing() =>
        new(PaymentStatusState.Processing);

    public static PaymentStatus Failed() =>
        new(PaymentStatusState.Failed);

    public static PaymentStatus Successful() =>
        new(PaymentStatusState.Successful);
}
