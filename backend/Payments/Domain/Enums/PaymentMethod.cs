using FrituurApp.Payments.Domain.Payments.DomainExceptions;
using FrituurApp.Shared.Domain;

namespace FrituurApp.Payments.Domain.Enums;

public enum PaymentMethodState
{
    Credit = 1,
    BankTransfer = 2
}

public sealed record PaymentMethod(PaymentMethodState State) : ValueObject
{
    public static PaymentMethod New(string method)
    {
        return method switch
        {
            nameof(PaymentMethodState.Credit) => Credit(),
            nameof(PaymentMethodState.BankTransfer) => BankTransfer(),
            _ => throw new InvalidPaymentMethodException(method)
        };
    }

    public static PaymentMethod New(PaymentMethodState method)
    {
        return method switch
        {
            PaymentMethodState.Credit => Credit(),
            PaymentMethodState.BankTransfer => BankTransfer(),
            _ => throw new InvalidPaymentMethodException(method.ToString())
        };
    }

    public static PaymentMethod Credit()
    {
        return new PaymentMethod(PaymentMethodState.Credit);
    }

    public static PaymentMethod BankTransfer()
    {
        return new PaymentMethod(PaymentMethodState.BankTransfer);
    }
}