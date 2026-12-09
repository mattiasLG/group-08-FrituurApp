using FrituurApp.Payments.Application.Contracts.Data;
using FrituurApp.Payments.Application.Payments;
using FrituurApp.Payments.Domain.Payments;
using FrituurApp.Payments.Domain.Payments.Events;
using FrituurApp.Payments.Domain.Tests.TestDoubles;
using FrituurApp.Shared.Exceptions;
using Xunit;

namespace FrituurApp.Payments.Domain.Tests;

public class PaymentUseCaseTests
{
    [Fact]
    public async Task MakePayment_ShouldCreateAndPersistPendingPayment()
    {
        InMemoryPaymentsUnitOfWork uow = new();
        MakePayment useCase = new(uow);
        Guid orderId = Guid.NewGuid();

        PaymentData payment = await useCase.Execute(new MakePaymentInput(
            orderId,
            12.50m,
            PaymentMethod.Credit,
            "4111111111111111",
            "123",
            12,
            2099));

        Assert.Equal(orderId, payment.OrderId);
        Assert.Equal(nameof(PaymentStatus.Pending), payment.Status);
        Assert.Equal(nameof(PaymentMethod.Credit), payment.Method);
        Assert.Equal(1, uow.Commits);
        Assert.True(uow.Payments.ContainsKey(new PaymentId(payment.Id)));
    }

    [Fact]
    public async Task MakePayment_WithOnlyExpiryMonth_ShouldThrow()
    {
        MakePayment useCase = new(new InMemoryPaymentsUnitOfWork());

        await Assert.ThrowsAsync<PaymentDomainException>(() => useCase.Execute(new MakePaymentInput(
            Guid.NewGuid(),
            12.50m,
            PaymentMethod.Credit,
            "4111111111111111",
            "123",
            ExpiryMonth: 12)));
    }

    [Fact]
    public async Task PayForOrder_ShouldProcessAndPersistSuccessfulPayment()
    {
        InMemoryPaymentsUnitOfWork uow = new();
        Payment payment = TestPayments.Credit();
        uow.Payments[payment.Id] = payment;
        TestPaymentProcessor processor = new(successful: true);

        PaymentData result = await new PayForOrder(uow, processor).Execute(new PayForOrderInput(payment.Id.Value));

        Assert.Equal(nameof(PaymentStatus.Successful), result.Status);
        Assert.Same(payment, processor.ProcessedPayment);
        Assert.Equal(1, uow.Commits);
        Assert.Single(payment.DomainEvents.OfType<PaymentSucceeded>());
    }

    [Fact]
    public async Task PayForOrder_WhenProcessingFails_ShouldNotRaisePaymentSucceeded()
    {
        InMemoryPaymentsUnitOfWork uow = new();
        Payment payment = TestPayments.Credit();
        uow.Payments[payment.Id] = payment;

        PaymentData result = await new PayForOrder(uow, new TestPaymentProcessor(successful: false))
            .Execute(new PayForOrderInput(payment.Id.Value));

        Assert.Equal(nameof(PaymentStatus.Failed), result.Status);
        Assert.Empty(payment.DomainEvents);
    }

    [Fact]
    public async Task PayForOrder_UnknownPayment_ShouldThrowNotFound()
    {
        PayForOrder useCase = new(new InMemoryPaymentsUnitOfWork(), new TestPaymentProcessor(successful: true));

        await Assert.ThrowsAsync<NotFoundException>(() => useCase.Execute(new PayForOrderInput(Guid.NewGuid())));
    }

    [Fact]
    public async Task PayForOrder_AlreadyProcessed_ShouldThrowConflict()
    {
        InMemoryPaymentsUnitOfWork uow = new();
        Payment payment = TestPayments.Credit();
        payment.TransitionStatus(PaymentStatus.Failed);
        uow.Payments[payment.Id] = payment;

        PayForOrder useCase = new(uow, new TestPaymentProcessor(successful: true));

        await Assert.ThrowsAsync<ConflictException>(() => useCase.Execute(new PayForOrderInput(payment.Id.Value)));
        Assert.Equal(0, uow.Commits);
    }

    [Fact]
    public async Task PaymentSucceededPolicy_ShouldNotifyCustomerAndKitchen()
    {
        TestPaymentConfirmationEmailSender emailSender = new();
        TestKitchenOrderSender kitchenSender = new();
        PaymentSucceeded succeeded = new(new PaymentId(Guid.NewGuid()), Guid.NewGuid());

        await new WhenPaymentSucceededNotifyCustomerAndKitchen(emailSender, kitchenSender).Execute(succeeded);

        Assert.Same(succeeded, emailSender.SentPayment);
        Assert.Same(succeeded, kitchenSender.SentPayment);
    }
}
