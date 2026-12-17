using FrituurApp.Payments.Domain.Payments.DomainExceptions;
using FrituurApp.Shared.Domain;

namespace FrituurApp.Payments.Domain.Enums;

public enum PaymentStatusState
{
    Pending = 1,
    Failed = 2,
    Successful = 3
}

public sealed record PaymentStatus(PaymentStatusState State) : ValueObject
{
    public static PaymentStatus New(string status)
    {
        return status switch
        {
            nameof(PaymentStatusState.Pending) => Pending(),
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
            PaymentStatusState.Failed => Failed(),
            PaymentStatusState.Successful => Successful(),
            _ => throw new InvalidPaymentStatusException(status.ToString())
        };
    }

    public static PaymentStatus Pending()
    {
        return new PaymentStatus(PaymentStatusState.Pending);
    }

    public static PaymentStatus Failed()
    {
        return new PaymentStatus(PaymentStatusState.Failed);
    }

    public static PaymentStatus Successful()
    {
        return new PaymentStatus(PaymentStatusState.Successful);
    }
}