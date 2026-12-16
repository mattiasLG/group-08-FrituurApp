using System.Globalization;
using FrituurApp.Payments.Domain.Entities;
using FrituurApp.Payments.Domain.Enums;
using FrituurApp.Payments.Domain.Events;
using FrituurApp.Payments.Domain.ValueObjects;

namespace FrituurApp.Payments.Domain.Tests;

public sealed class PaymentDomainTests
{
    private static Payment CreateCreditPayment() => Payment.Create(
        Guid.NewGuid(), PaymentMethod.Credit, PaymentAmount.Create(12.50m),
        CardNumber.Create("4111111111111111"), Cvv.Create("123"), ExpiryDate.Create(12, 2099));

    [Fact]
    public void Create_CreditPayment_SetsIdentityAndPendingStatus()
    {
        var orderId = Guid.NewGuid();
        var payment = Payment.Create(orderId, PaymentMethod.Credit, PaymentAmount.Create(12.50m),
            CardNumber.Create("4111111111111111"), Cvv.Create("123"), ExpiryDate.Create(12, 2099));

        Assert.NotEqual(Guid.Empty, payment.Id);
        Assert.Equal(orderId, payment.OrderId);
        Assert.Equal(PaymentMethod.Credit, payment.Method);
        Assert.Equal(PaymentStatus.Pending, payment.Status);
        Assert.Equal(12.50m, payment.Amount.Value);
        Assert.Empty(payment.DomainEvents);
    }

    [Fact]
    public void Create_BankTransferPayment_AllowsNoCardDetails()
    {
        var payment = Payment.Create(Guid.NewGuid(), PaymentMethod.BankTransfer, PaymentAmount.Create(8m));

        Assert.Equal(PaymentMethod.BankTransfer, payment.Method);
        Assert.Null(payment.CardNumber);
        Assert.Null(payment.Cvv);
        Assert.Null(payment.ExpiryDate);
        Assert.Equal(PaymentStatus.Pending, payment.Status);
    }

    [Fact]
    public void Create_RejectsEmptyOrderId() =>
        Assert.Throws<ArgumentException>(() => Payment.Create(Guid.Empty, PaymentMethod.BankTransfer, PaymentAmount.Create(1m)));

    [Fact]
    public void Create_RejectsNullAmount() =>
        Assert.Throws<ArgumentNullException>(() => Payment.Create(Guid.NewGuid(), PaymentMethod.BankTransfer, null!));

    [Fact]
    public void Create_RejectsUnknownPaymentMethod() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Payment.Create(Guid.NewGuid(), (PaymentMethod)999, PaymentAmount.Create(1m)));

    [Fact]
    public void Create_CreditWithoutCardDetails_Throws()
    {
        Assert.Throws<ArgumentException>(() => Payment.Create(Guid.NewGuid(), PaymentMethod.Credit, PaymentAmount.Create(1m)));
    }

    [Fact]
    public void Create_BankTransferWithCardDetails_Throws()
    {
        Assert.Throws<ArgumentException>(() => Payment.Create(Guid.NewGuid(), PaymentMethod.BankTransfer,
            PaymentAmount.Create(1m), CardNumber.Create("4111111111111111"), Cvv.Create("123"), ExpiryDate.Create(12, 2099)));
    }

    [Fact]
    public void TransitionStatus_ToSuccessful_RaisesEventWithPaymentAndOrderIds()
    {
        var payment = CreateCreditPayment();
        payment.TransitionStatus(PaymentStatus.Successful);

        var succeeded = Assert.IsType<PaymentSucceededEvent>(Assert.Single(payment.DomainEvents));
        Assert.Equal(payment.Id, succeeded.PaymentId);
        Assert.Equal(payment.OrderId, succeeded.OrderId);
        Assert.Equal(PaymentStatus.Successful, payment.Status);
    }

    [Fact]
    public void TransitionStatus_ToFailed_DoesNotRaiseSuccessEvent()
    {
        var payment = CreateCreditPayment();
        payment.TransitionStatus(PaymentStatus.Failed);

        Assert.Equal(PaymentStatus.Failed, payment.Status);
        Assert.Empty(payment.DomainEvents);
    }

    [Fact]
    public void TransitionStatus_ToSameStatus_IsNoOp()
    {
        var payment = CreateCreditPayment();
        payment.TransitionStatus(PaymentStatus.Pending);
        Assert.Equal(PaymentStatus.Pending, payment.Status);
        Assert.Empty(payment.DomainEvents);
    }

    [Theory]
    [InlineData(PaymentStatus.Successful)]
    [InlineData(PaymentStatus.Failed)]
    public void TransitionStatus_FromTerminalStatus_Throws(PaymentStatus terminalStatus)
    {
        var payment = CreateCreditPayment();
        payment.TransitionStatus(terminalStatus);

        Assert.Throws<InvalidOperationException>(() => payment.TransitionStatus(
            terminalStatus == PaymentStatus.Successful ? PaymentStatus.Failed : PaymentStatus.Successful));
    }

    [Fact]
    public void TransitionStatus_RejectsUnknownStatus() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateCreditPayment().TransitionStatus((PaymentStatus)999));

    [Fact]
    public void ClearDomainEvents_RemovesRaisedEvents()
    {
        var payment = CreateCreditPayment();
        payment.TransitionStatus(PaymentStatus.Successful);
        payment.ClearDomainEvents();
        Assert.Empty(payment.DomainEvents);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void PaymentAmount_RejectsZeroOrNegative(decimal amount) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => PaymentAmount.Create(amount));

    [Fact]
    public void PaymentAmount_RoundsToTwoDecimalsAwayFromZero()
    {
        var amount = PaymentAmount.Create(1.235m);

        Assert.Equal(1.24m, amount.Value);
        Assert.Equal("1.24", amount.Value.ToString("0.00", CultureInfo.InvariantCulture));
    }

    [Fact]
    public void PaymentAmount_RejectsValueThatRoundsToZero() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => PaymentAmount.Create(0.001m));

    [Theory]
    [InlineData("4111 1111 1111 1111", "4111111111111111")]
    [InlineData("4111-1111-1111-1111", "4111111111111111")]
    public void CardNumber_NormalizesSeparators(string input, string expected)
    {
        Assert.Equal(expected, CardNumber.Create(input).Value);
    }

    [Theory]
    [InlineData("12345678901")]
    [InlineData("12345678901234567890")]
    [InlineData("4111abcd11111111")]
    public void CardNumber_RejectsInvalidInput(string input) =>
        Assert.Throws<ArgumentException>(() => CardNumber.Create(input));

    [Fact]
    public void CardNumber_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => CardNumber.Create(null!));

    [Fact]
    public void CardNumber_ToString_MasksAllButLastFourDigits()
    {
        Assert.Equal("**** **** **** 1111", CardNumber.Create("4111111111111111").ToString());
    }

    [Theory]
    [InlineData("123")]
    [InlineData("1234")]
    public void Cvv_AcceptsThreeOrFourDigits(string value) => Assert.Equal(value, Cvv.Create(value).Value);

    [Theory]
    [InlineData("12")]
    [InlineData("12345")]
    [InlineData("12a")]
    public void Cvv_RejectsInvalidInput(string value) => Assert.Throws<ArgumentException>(() => Cvv.Create(value));

    [Fact]
    public void Cvv_RejectsNull() => Assert.Throws<ArgumentNullException>(() => Cvv.Create(null!));

    [Fact]
    public void Cvv_ToString_NeverRevealsValue() => Assert.Equal("****", Cvv.Create("123").ToString());

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    public void ExpiryDate_RejectsMonthOutsideRange(int month) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => ExpiryDate.Create(month, 2099));

    [Fact]
    public void ExpiryDate_RejectsExpiredMonth()
    {
        var previousMonth = DateOnly.FromDateTime(DateTime.UtcNow).AddMonths(-1);
        Assert.Throws<ArgumentException>(() => ExpiryDate.Create(previousMonth.Month, previousMonth.Year));
    }

    [Fact]
    public void ExpiryDate_AcceptsFutureMonth()
    {
        var expiry = ExpiryDate.Create(12, 2099);
        Assert.Equal(12, expiry.Month);
        Assert.Equal(2099, expiry.Year);
    }
}
