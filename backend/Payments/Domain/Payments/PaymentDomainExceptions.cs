using FrituurApp.Payments.Domain.Enums;
using FrituurApp.Shared.Domain;

namespace FrituurApp.Payments.Domain.Payments.DomainExceptions;

public class PaymentDomainException(string message) : DomainException(message)
{
}

public sealed class EmptyPaymentOrderIdException : PaymentDomainException
{
    public EmptyPaymentOrderIdException()
        : base("Empty Order ID has been passed.")
    {
    }
}

public sealed class InvalidPaymentAmountException : PaymentDomainException
{
    public InvalidPaymentAmountException()
        : base("Invalid payment amount has been passed.")
    {
    }
}

public sealed class InvalidPaymentMethodException : PaymentDomainException
{
    public InvalidPaymentMethodException(string method)
        : base($"Invalid payment method was given: {method}.")
    {
    }
}

public sealed class InvalidPaymentStatusException : PaymentDomainException
{
    public InvalidPaymentStatusException(string status)
        : base($"Invalid payment status was given: {status}.")
    {
    }
}

public sealed class MissingPaymentCardDetailsException : PaymentDomainException
{
    public MissingPaymentCardDetailsException()
        : base("Credit card payments require a card number, CVV, and expiry date.")
    {
    }
}

public sealed class UnexpectedPaymentCardDetailsException : PaymentDomainException
{
    public UnexpectedPaymentCardDetailsException()
        : base("Bank transfer payments cannot include card details.")
    {
    }
}

public sealed class InvalidPaymentStatusTransitionException : PaymentDomainException
{
    public InvalidPaymentStatusTransitionException(
        PaymentStatus currentStatus,
        PaymentStatus newStatus)
        : base($"Cannot change payment status from {currentStatus} to {newStatus}.")
    {
    }
}
