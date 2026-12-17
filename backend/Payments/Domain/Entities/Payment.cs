using FrituurApp.Payments.Domain.Enums;
using FrituurApp.Payments.Domain.Events;
using FrituurApp.Payments.Domain.Payments.DomainExceptions;
using FrituurApp.Payments.Domain.ValueObjects;
using FrituurApp.Shared.Domain;


namespace FrituurApp.Payments.Domain.Entities;

public readonly record struct PaymentId(Guid Value) : IEntityId;
public readonly record struct OrderId(Guid Value) : IEntityId;

public sealed class Payment : AggregateRoot<PaymentId>
{
    public OrderId OrderId { get; private set; }
    public PaymentMethod Method { get; private set; }
    public CardNumber? CardNumber { get; private set; }
    public PaymentAmount Amount { get; private set; }
    public PaymentStatus Status { get; private set; }
    public Cvv? Cvv { get; private set; }
    public ExpiryDate? ExpiryDate { get; private set; }

    private Payment()
    {
        Amount = null!;
        Method = null!;
        Status = PaymentStatus.Pending();
    }

    private Payment(
        PaymentId id,
        OrderId orderId,
        PaymentMethod method,
        CardNumber? cardNumber,
        PaymentAmount amount,
        Cvv? cvv,
        ExpiryDate? expiryDate
    ) : base(id)
    {
        OrderId = orderId;
        Method = method;
        CardNumber = cardNumber;
        Amount = amount;
        Cvv = cvv;
        ExpiryDate = expiryDate;
        Status = PaymentStatus.Pending();
    }

    public static Payment Create(
        OrderId orderId,
        PaymentMethod method,
        PaymentAmount amount,
        CardNumber? cardNumber = null,
        Cvv? cvv = null,
        ExpiryDate? expiryDate = null,
        PaymentId? id = null
    )
    {
        Payment payment = new(
            id ?? EntityId.New<PaymentId>(),
            orderId,
            method,
            cardNumber,
            amount,
            cvv,
            expiryDate
        );

        payment.ValidateState();

        return payment;
    }

    public void TransitionStatus(PaymentStatus newStatus)
    {
        ArgumentNullException.ThrowIfNull(newStatus);

        if (Status == newStatus)
            return;

        if (Status != PaymentStatus.Pending() ||
            newStatus == PaymentStatus.Pending())
        {
            throw new InvalidOperationException(
                $"Cannot change payment status from {Status.State} to {newStatus.State}.");
        }

        Status = newStatus;

        if (Status == PaymentStatus.Successful())
            RaiseDomainEvent(new PaymentSucceededEvent(Id, OrderId));
    }

    public void Update(
        PaymentMethod method,
        PaymentAmount amount,
        CardNumber? cardNumber = null,
        Cvv? cvv = null,
        ExpiryDate? expiryDate = null
    )
    {
        if (Status != PaymentStatus.Pending())
        {
            throw new InvalidOperationException(
                $"Cannot update payment details when payment status is {Status.State}.");
        }

        // Validate incoming values before modifying the aggregate.
        ValidatePaymentDetails(method, amount, cardNumber, cvv, expiryDate);

        Method = method;
        Amount = amount;
        CardNumber = cardNumber;
        Cvv = cvv;
        ExpiryDate = expiryDate;
    }

    public override void ValidateState()
    {
        BaseDomainAsserts.EnsureNotEmpty<EmptyPaymentOrderIdException>(
            OrderId.Value == Guid.Empty
                ? string.Empty
                : OrderId.Value.ToString()
        );

        ValidatePaymentDetails(
            Method,
            Amount,
            CardNumber,
            Cvv,
            ExpiryDate
        );
    }

    private static void ValidatePaymentDetails(
        PaymentMethod method,
        PaymentAmount amount,
        CardNumber? cardNumber,
        Cvv? cvv,
        ExpiryDate? expiryDate
    )
    {
        ArgumentNullException.ThrowIfNull(method);

        BaseDomainAsserts.EnsureNotEmpty<InvalidPaymentAmountException>(
            amount
        );

        if (method.State == PaymentMethodState.Credit)
        {
            if (cardNumber is null || cvv is null || expiryDate is null)
                throw new MissingPaymentCardDetailsException();
        }

        if (method.State == PaymentMethodState.BankTransfer)
        {
            if (cardNumber is not null || cvv is not null || expiryDate is not null)
                throw new UnexpectedPaymentCardDetailsException();
        }
    }
}
