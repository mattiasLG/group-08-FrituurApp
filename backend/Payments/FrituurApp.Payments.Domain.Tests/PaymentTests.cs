using FrituurApp.Payments.Domain.Payments;
using FrituurApp.Payments.Domain.Payments.Events;
using FrituurApp.Payments.Domain.Payments.ValueObjects;
using Xunit;

namespace FrituurApp.Payments.Domain.Tests;

public class PaymentTests
{
    [Fact]
    public void CreateCreditPayment_ShouldStartPending()
    {
        Payment payment = TestPayments.Credit();

        Assert.NotEqual(Guid.Empty, payment.Id.Value);
        Assert.Equal(PaymentStatus.Pending, payment.Status);
        Assert.Equal(PaymentMethod.Credit, payment.Method);
        Assert.Equal(12.50m, payment.Amount.Value);
    }

    [Fact]
    public void TransitionStatusToSuccessful_ShouldRaiseEventWithOrderId()
    {
        Payment payment = TestPayments.Credit();

        payment.TransitionStatus(PaymentStatus.Successful);

        Assert.Equal(PaymentStatus.Successful, payment.Status);
        Assert.Contains(
            payment.DomainEvents,
            domainEvent => domainEvent is PaymentSucceeded succeeded &&
                succeeded.PaymentId == payment.Id &&
                succeeded.OrderId == payment.OrderId);
    }

    [Fact]
    public void TransitionStatusToFailed_ShouldNotRaiseEvent()
    {
        Payment payment = TestPayments.Credit();

        payment.TransitionStatus(PaymentStatus.Failed);

        Assert.Equal(PaymentStatus.Failed, payment.Status);
        Assert.Empty(payment.DomainEvents);
    }

    [Fact]
    public void TransitionStatusFromTerminalState_ShouldThrow()
    {
        Payment payment = TestPayments.Credit();
        payment.TransitionStatus(PaymentStatus.Failed);

        Assert.Throws<PaymentDomainException>(() => payment.TransitionStatus(PaymentStatus.Successful));
        Assert.Empty(payment.DomainEvents);
    }

    [Fact]
    public void CreateCreditPaymentWithoutCardDetails_ShouldThrow()
    {
        Assert.Throws<PaymentDomainException>(() =>
            Payment.Create(Guid.NewGuid(), PaymentMethod.Credit, PaymentAmount.Create(12.50m)));
    }

    [Fact]
    public void CreateBankTransferWithCardDetails_ShouldThrow()
    {
        Assert.Throws<PaymentDomainException>(() =>
            Payment.Create(
                Guid.NewGuid(),
                PaymentMethod.BankTransfer,
                PaymentAmount.Create(12.50m),
                CardNumber.Create("4111111111111111")));
    }

    [Fact]
    public void CreatePaymentWithoutOrder_ShouldThrow()
    {
        Assert.Throws<PaymentDomainException>(() =>
            Payment.Create(Guid.Empty, PaymentMethod.BankTransfer, PaymentAmount.Create(12.50m)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(0.004)]
    public void PaymentAmountBelowOneCent_ShouldThrow(decimal amount)
    {
        Assert.Throws<PaymentDomainException>(() => PaymentAmount.Create(amount));
    }

    [Fact]
    public void CardNumberToString_ShouldMaskNumber()
    {
        CardNumber cardNumber = CardNumber.Create("4111 1111 1111 1111");

        Assert.Equal("**** **** **** 1111", cardNumber.ToString());
    }
}
