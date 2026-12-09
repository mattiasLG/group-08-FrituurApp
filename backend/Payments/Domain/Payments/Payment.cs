using FrituurApp.Payments.Domain.Payments.Events;
using FrituurApp.Payments.Domain.Payments.ValueObjects;
using FrituurApp.Shared.Domain;

namespace FrituurApp.Payments.Domain.Payments;

public sealed class Payment : AggregateRoot<PaymentId>
{
    public Guid OrderId { get; private set; }
    public PaymentMethod Method { get; private set; }
    public PaymentAmount Amount { get; private set; }
    public PaymentStatus Status { get; private set; }

    // Card data is only used to authorize the payment and is never stored.
    public CardNumber? CardNumber { get; private set; }
    public Cvv? Cvv { get; private set; }
    public ExpiryDate? ExpiryDate { get; private set; }

    // Required by EF Core
    private Payment()
    {
        Amount = null!;
    }

    private Payment(
        PaymentId id,
        Guid orderId,
        PaymentMethod method,
        PaymentAmount amount,
        CardNumber? cardNumber,
        Cvv? cvv,
        ExpiryDate? expiryDate) : base(id)
    {
        OrderId = orderId;
        Method = method;
        Amount = amount;
        CardNumber = cardNumber;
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
        ArgumentNullException.ThrowIfNull(amount);

        if (orderId == Guid.Empty)
            throw new PaymentDomainException("Order ID cannot be empty.");

        if (!Enum.IsDefined(method))
            throw new PaymentDomainException("Unknown payment method.");

        if (method == PaymentMethod.Credit && (cardNumber is null || cvv is null || expiryDate is null))
            throw new PaymentDomainException("Credit payments require a card number, CVV, and expiry date.");

        if (method == PaymentMethod.BankTransfer && (cardNumber is not null || cvv is not null || expiryDate is not null))
            throw new PaymentDomainException("Bank transfer payments cannot include card details.");

        Payment payment = new(EntityId.New<PaymentId>(), orderId, method, amount, cardNumber, cvv, expiryDate);
        payment.ValidateState();

        return payment;
    }

    public void TransitionStatus(PaymentStatus newStatus)
    {
        if (!Enum.IsDefined(newStatus))
            throw new PaymentDomainException("Unknown payment status.");

        if (Status == newStatus)
            return;

        if (Status != PaymentStatus.Pending || newStatus == PaymentStatus.Pending)
            throw new PaymentDomainException($"Cannot change payment status from {Status} to {newStatus}.");

        Status = newStatus;

        if (Status == PaymentStatus.Successful)
            RaiseDomainEvent(new PaymentSucceeded(Id, OrderId));
    }

    public override void ValidateState()
    {
        if (OrderId == Guid.Empty)
            throw new PaymentDomainException("Order ID cannot be empty.");

        ArgumentNullException.ThrowIfNull(Amount);
    }
}
