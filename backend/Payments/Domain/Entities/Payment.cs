using FrituurApp.Payments.Domain.Enums;
using FrituurApp.Payments.Domain.Events;
using FrituurApp.Payments.Domain.ValueObjects;

namespace FrituurApp.Payments.Domain.Entities;

public sealed class Payment : AggregateRoot
{
    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public PaymentMethod Method { get; private set; }
    public CardNumber? CardNumber { get; private set; }
    public PaymentAmount Amount { get; private set; }
    public PaymentStatus Status { get; private set; }
    public Cvv? Cvv { get; private set; }
    public ExpiryDate? ExpiryDate { get; private set; }

    private Payment()
    {
        Amount = null!;
    }

    private Payment(
        Guid id,
        Guid orderId,
        PaymentMethod method,
        CardNumber? cardNumber,
        PaymentAmount amount,
        Cvv? cvv,
        ExpiryDate? expiryDate)
    {
        Id = id;
        OrderId = orderId;
        Method = method;
        CardNumber = cardNumber;
        Amount = amount;
        Cvv = cvv;
        ExpiryDate = expiryDate;
        Status = PaymentStatus.Pending;
    }

    public static Payment Create(
        Guid orderId,
        PaymentMethod method,
        PaymentAmount amount,
        CardNumber? cardNumber = null,
        Cvv? cvv = null,
        ExpiryDate? expiryDate = null)
    {
        if (orderId == Guid.Empty)
            throw new ArgumentException("Order ID cannot be empty.", nameof(orderId));

        ArgumentNullException.ThrowIfNull(amount);

        if (!Enum.IsDefined(method))
            throw new ArgumentOutOfRangeException(nameof(method), "Unknown payment method.");

        if (method == PaymentMethod.Credit &&
            (cardNumber is null || cvv is null || expiryDate is null))
        {
            throw new ArgumentException(
                "Credit payments require a card number, CVV, and expiry date.");
        }

        if (method == PaymentMethod.BankTransfer &&
            (cardNumber is not null || cvv is not null || expiryDate is not null))
        {
            throw new ArgumentException(
                "Bank transfer payments cannot include card details.");
        }

        return new Payment(
            Guid.NewGuid(),
            orderId,
            method,
            cardNumber,
            amount,
            cvv,
            expiryDate);
    }

    public void TransitionStatus(PaymentStatus newStatus)
    {
        if (!Enum.IsDefined(newStatus))
            throw new ArgumentOutOfRangeException(nameof(newStatus), "Unknown payment status.");

        if (Status == newStatus)
            return;

        if (Status != PaymentStatus.Pending ||
            newStatus == PaymentStatus.Pending)
        {
            throw new InvalidOperationException(
                $"Cannot change payment status from {Status} to {newStatus}.");
        }

        Status = newStatus;

        if (Status == PaymentStatus.Successful)
            Raise(new PaymentSucceededEvent(Id, OrderId));
    }
}
