namespace FrituurApp.Payments.Domain.Tests;

public class PaymentTests
{
    [Fact]
    public void CreateCreditPayment_ShouldStartPending()
    {
        var payment = CreateCreditPayment();

        Assert.NotEqual(Guid.Empty, payment.Id);
        Assert.Equal(PaymentStatus.Pending, payment.Status);
        Assert.Equal(PaymentMethod.Credit, payment.Method);
        Assert.Equal(12.50m, payment.Amount.Value);
    }

    [Fact]
    public void TransitionStatusToSuccessful_ShouldRaiseEventWithOrderId()
    {
        var payment = CreateCreditPayment();

        payment.TransitionStatus(PaymentStatus.Successful);

        Assert.Equal(PaymentStatus.Successful, payment.Status);
        Assert.Contains(
            payment.DomainEvents,
            domainEvent => domainEvent is PaymentSucceededEvent succeeded &&
                succeeded.PaymentId == payment.Id &&
                succeeded.OrderId == payment.OrderId);
    }

    [Fact]
    public void TransitionStatusFromTerminalState_ShouldThrow()
    {
        var payment = CreateCreditPayment();
        payment.TransitionStatus(PaymentStatus.Failed);

        Assert.Throws<InvalidOperationException>(
            () => payment.TransitionStatus(PaymentStatus.Successful));
        Assert.Empty(payment.DomainEvents);
    }

    [Fact]
    public void CreateCreditPaymentWithoutCardDetails_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() =>
            Payment.Create(
                Guid.NewGuid(),
                PaymentMethod.Credit,
                PaymentAmount.Create(12.50m)));
    }

    [Fact]
    public void CardNumberToString_ShouldMaskNumber()
    {
        var cardNumber = CardNumber.Create("4111 1111 1111 1111");

        Assert.Equal("**** **** **** 1111", cardNumber.ToString());
    }

    private static Payment CreateCreditPayment() =>
        Payment.Create(
            Guid.NewGuid(),
            PaymentMethod.Credit,
            PaymentAmount.Create(12.50m),
            CardNumber.Create("4111111111111111"),
            Cvv.Create("123"),
            ExpiryDate.Create(12, 2099));
}
