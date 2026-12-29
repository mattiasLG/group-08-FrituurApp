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

    public PaymentAmount Amount { get; private set; }

    public PaymentMethod? Method { get; private set; }

    public PaymentStatus Status { get; private set; }

    public PaymentReference? ProviderReference { get; private set; }

    private Payment()
    {
        Amount = null!;
        Status = PaymentStatus.Pending();
    }

    private Payment(
        PaymentId id,
        OrderId orderId,
        PaymentAmount amount
    ) : base(id)
    {
        OrderId = orderId;
        Amount = amount;
        Status = PaymentStatus.Pending();
    }

    public static Payment Create(
        OrderId orderId,
        PaymentAmount amount,
        PaymentId? id = null)
    {
        Payment payment = new(
            id ?? EntityId.New<PaymentId>(),
            orderId,
            amount
        );

        payment.ValidateState();

        return payment;
    }

    // Customer selects their preferred payment method.
    public void SelectPaymentMethod(PaymentMethod method)
    {
        ArgumentNullException.ThrowIfNull(method);

        EnsurePending();

        Method = method;
    }

    // Payment processing starts.
    public void MarkAsProcessing(
        PaymentReference? providerReference = null)
    {
        EnsurePending();

        if (Method is null)
        {
            throw new InvalidOperationException(
                "A payment method must be selected before processing.");
        }

        Status = PaymentStatus.Processing();
        ProviderReference = providerReference;
    }

    // Payment was successfully processed.
    public void MarkAsSuccessful()
    {
        EnsureProcessing();

        Status = PaymentStatus.Successful();

        RaiseDomainEvent(
            new PaymentResultEvent(Id, OrderId, true));
    }

    // Payment processing failed.
    public void MarkAsFailed()
    {
        EnsureProcessing();

        Status = PaymentStatus.Failed();

        RaiseDomainEvent(
            new PaymentResultEvent(Id, OrderId, false));
    }

    private void EnsurePending()
    {
        if (Status != PaymentStatus.Pending())
        {
            throw new InvalidOperationException(
                $"Payment must be pending. Current status: {Status.State}.");
        }
    }

    private void EnsureProcessing()
    {
        if (Status != PaymentStatus.Processing())
        {
            throw new InvalidOperationException(
                $"Payment must be processing. Current status: {Status.State}.");
        }
    }

    public override void ValidateState()
    {
        BaseDomainAsserts.EnsureNotEmpty<EmptyPaymentOrderIdException>(
            OrderId.Value == Guid.Empty
                ? string.Empty
                : OrderId.Value.ToString()
        );

        BaseDomainAsserts.EnsureNotEmpty<InvalidPaymentAmountException>(
            Amount
        );

        ArgumentNullException.ThrowIfNull(Status);
    }
}
