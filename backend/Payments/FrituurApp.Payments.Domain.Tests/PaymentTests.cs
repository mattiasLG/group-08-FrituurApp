using FrituurApp.Payments.Application.Policies;
using FrituurApp.Payments.Application.Ports;
using FrituurApp.Payments.Application.UseCases.MakePayment;
using FrituurApp.Payments.Application.UseCases.PayForOrder;
using FrituurApp.Payments.Domain.Entities;
using FrituurApp.Payments.Domain.Enums;
using FrituurApp.Payments.Domain.Events;
using FrituurApp.Payments.Domain.Repositories;
using FrituurApp.Payments.Domain.ValueObjects;
using Xunit;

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

    [Fact]
    public async Task MakePayment_ShouldCreateAndPersistPendingPayment()
    {
        var repository = new TestPaymentRepository();
        var useCase = new MakePaymentUseCase(new TestPaymentUnitOfWork(repository));
        var orderId = Guid.NewGuid();

        var payment = await useCase.HandleAsync(
            new MakePaymentCommand(
                orderId,
                12.50m,
                PaymentMethod.Credit,
                "4111111111111111",
                "123",
                12,
                2099));

        Assert.Equal(orderId, payment.OrderId);
        Assert.Equal(PaymentStatus.Pending, payment.Status);
        Assert.Same(payment, repository.AddedPayment);
    }

    [Fact]
    public async Task PayForOrder_ShouldProcessAndPersistSuccessfulPayment()
    {
        var repository = new TestPaymentRepository();
        var payment = CreateCreditPayment();
        repository.StoredPayment = payment;
        var processor = new TestPaymentProcessor(successful: true);
        var emailSender = new TestPaymentConfirmationEmailSender();
        var kitchenSender = new TestKitchenOrderSender();
        var policy = new PaymentSucceededPolicy(emailSender, kitchenSender);
        var useCase = new PayForOrderUseCase(new TestPaymentUnitOfWork(repository), processor, policy);

        var result = await useCase.HandleAsync(new PayForOrderCommand(payment.Id));

        Assert.Equal(PaymentStatus.Successful, result.Status);
        Assert.Same(payment, repository.UpdatedPayment);
        Assert.Same(payment, processor.ProcessedPayment);
        Assert.NotNull(emailSender.SentPayment);
        Assert.NotNull(kitchenSender.SentPayment);
    }

    [Fact]
    public async Task PayForOrder_WhenProcessingFails_ShouldNotTriggerSuccessPolicy()
    {
        var repository = new TestPaymentRepository();
        var payment = CreateCreditPayment();
        repository.StoredPayment = payment;
        var emailSender = new TestPaymentConfirmationEmailSender();
        var kitchenSender = new TestKitchenOrderSender();
        var policy = new PaymentSucceededPolicy(emailSender, kitchenSender);
        var useCase = new PayForOrderUseCase(
            new TestPaymentUnitOfWork(repository),
            new TestPaymentProcessor(successful: false),
            policy);

        var result = await useCase.HandleAsync(new PayForOrderCommand(payment.Id));

        Assert.Equal(PaymentStatus.Failed, result.Status);
        Assert.Null(emailSender.SentPayment);
        Assert.Null(kitchenSender.SentPayment);
    }

    private static Payment CreateCreditPayment() =>
        Payment.Create(
            Guid.NewGuid(),
            PaymentMethod.Credit,
            PaymentAmount.Create(12.50m),
            CardNumber.Create("4111111111111111"),
            Cvv.Create("123"),
            ExpiryDate.Create(12, 2099));

    private sealed class TestPaymentRepository : IPaymentRepository
    {
        public Payment? StoredPayment { get; set; }
        public Payment? AddedPayment { get; private set; }
        public Payment? UpdatedPayment { get; private set; }

        public Task<Payment?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(StoredPayment?.Id == id ? StoredPayment : null);

        public Task AddAsync(
            Payment payment,
            CancellationToken cancellationToken = default)
        {
            AddedPayment = payment;
            StoredPayment = payment;
            return Task.CompletedTask;
        }

        public Task UpdateAsync(
            Payment payment,
            CancellationToken cancellationToken = default)
        {
            UpdatedPayment = payment;
            return Task.CompletedTask;
        }
    }

    private sealed class TestPaymentUnitOfWork(TestPaymentRepository repository) : IPaymentUnitOfWork
    {
        public Task Do() => Task.CompletedTask;

        public Task DoAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.CompletedTask;
        }

        public Task Save<TRepository>(FrituurApp.Shared.Domain.IAggregateRoot aggregateRoot)
            where TRepository : FrituurApp.Shared.Domain.IRepository =>
            throw new NotSupportedException();

        public TRepository Repo<TRepository>()
            where TRepository : FrituurApp.Shared.Domain.IRepository =>
            (TRepository)(object)repository;
    }

    private sealed class TestPaymentProcessor(bool successful) : IPaymentProcessor
    {
        public Payment? ProcessedPayment { get; private set; }

        public Task<bool> TryProcessPaymentAsync(
            Payment payment,
            CancellationToken cancellationToken = default)
        {
            ProcessedPayment = payment;
            return Task.FromResult(successful);
        }
    }

    private sealed class TestPaymentConfirmationEmailSender : IPaymentConfirmationEmailSender
    {
        public PaymentSucceededEvent? SentPayment { get; private set; }

        public Task SendPaymentConfirmationAsync(
            PaymentSucceededEvent payment,
            CancellationToken cancellationToken = default)
        {
            SentPayment = payment;
            return Task.CompletedTask;
        }
    }

    private sealed class TestKitchenOrderSender : IKitchenOrderSender
    {
        public PaymentSucceededEvent? SentPayment { get; private set; }

        public Task SendOrderToKitchenAsync(
            PaymentSucceededEvent payment,
            CancellationToken cancellationToken = default)
        {
            SentPayment = payment;
            return Task.CompletedTask;
        }
    }
}
