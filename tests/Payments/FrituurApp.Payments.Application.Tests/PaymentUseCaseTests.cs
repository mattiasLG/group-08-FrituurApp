using FrituurApp.Payments.Application.Policies;
using FrituurApp.Payments.Application.Ports;
using FrituurApp.Payments.Application.Contracts.Data;
using FrituurApp.Payments.Application.Contracts.Ports;
using FrituurApp.Payments.Application.UseCases.GetPayment;
using FrituurApp.Payments.Application.UseCases.MakePayment;
using FrituurApp.Payments.Application.UseCases.PayForOrder;
using FrituurApp.Payments.Domain.Entities;
using FrituurApp.Payments.Domain.Enums;
using FrituurApp.Payments.Domain.Events;
using FrituurApp.Payments.Domain.Repositories;
using FrituurApp.Payments.Domain.ValueObjects;

namespace FrituurApp.Payments.Application.Tests;

public sealed class PaymentUseCaseTests
{
    private static Payment CreatePayment() => Payment.Create(
        Guid.NewGuid(), PaymentMethod.Credit, PaymentAmount.Create(19.95m),
        CardNumber.Create("4111111111111111"), Cvv.Create("123"), ExpiryDate.Create(12, 2099));

    [Fact]
    public async Task MakePayment_CreatesAndPersistsPendingCreditPayment()
    {
        var repository = new FakePaymentRepository();
        var useCase = new MakePaymentUseCase(new FakePaymentUnitOfWork(repository));
        var orderId = Guid.NewGuid();

        var payment = await useCase.HandleAsync(new MakePaymentCommand(
            orderId, 12.345m, PaymentMethod.Credit, "4111 1111 1111 1111", "123", 12, 2099));

        Assert.Equal(orderId, payment.OrderId);
        Assert.Equal(12.35m, payment.Amount.Value);
        Assert.Equal(PaymentStatus.Pending, payment.Status);
        Assert.Equal(PaymentMethod.Credit, payment.Method);
        Assert.Equal("4111111111111111", payment.CardNumber!.Value);
        Assert.Same(payment, repository.AddedPayment);
        Assert.Equal(1, repository.AddCalls);
    }

    [Fact]
    public async Task MakePayment_CreatesBankTransferWithoutCardDetails()
    {
        var repository = new FakePaymentRepository();
        var payment = await new MakePaymentUseCase(new FakePaymentUnitOfWork(repository)).HandleAsync(
            new MakePaymentCommand(Guid.NewGuid(), 8m, PaymentMethod.BankTransfer));

        Assert.Equal(PaymentMethod.BankTransfer, payment.Method);
        Assert.Null(payment.CardNumber);
        Assert.Null(payment.Cvv);
        Assert.Null(payment.ExpiryDate);
        Assert.Same(payment, repository.AddedPayment);
    }

    [Fact]
    public async Task MakePayment_NullCommand_Throws()
    {
        var useCase = new MakePaymentUseCase(new FakePaymentUnitOfWork(new FakePaymentRepository()));
        await Assert.ThrowsAsync<ArgumentNullException>(() => useCase.HandleAsync(null!));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    public async Task MakePayment_InvalidAmount_ThrowsWithoutSaving(decimal amount)
    {
        var repository = new FakePaymentRepository();
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            new MakePaymentUseCase(new FakePaymentUnitOfWork(repository)).HandleAsync(
                new MakePaymentCommand(Guid.NewGuid(), amount, PaymentMethod.BankTransfer)));
        Assert.Equal(0, repository.AddCalls);
    }

    [Fact]
    public async Task MakePayment_CreditWithoutCardDetails_ThrowsWithoutSaving()
    {
        var repository = new FakePaymentRepository();
        await Assert.ThrowsAsync<ArgumentException>(() =>
            new MakePaymentUseCase(new FakePaymentUnitOfWork(repository)).HandleAsync(
                new MakePaymentCommand(Guid.NewGuid(), 5m, PaymentMethod.Credit)));
        Assert.Equal(0, repository.AddCalls);
    }

    [Fact]
    public async Task MakePayment_OnlyOneExpiryComponent_Throws()
    {
        var repository = new FakePaymentRepository();
        await Assert.ThrowsAsync<ArgumentException>(() =>
            new MakePaymentUseCase(new FakePaymentUnitOfWork(repository)).HandleAsync(
                new MakePaymentCommand(Guid.NewGuid(), 5m, PaymentMethod.BankTransfer, ExpiryMonth: 12)));
        Assert.Equal(0, repository.AddCalls);
    }

    [Fact]
    public async Task MakePayment_PassesCancellationTokenToRepository()
    {
        var repository = new FakePaymentRepository();
        using var cts = new CancellationTokenSource();
        await new MakePaymentUseCase(new FakePaymentUnitOfWork(repository)).HandleAsync(
            new MakePaymentCommand(Guid.NewGuid(), 5m, PaymentMethod.BankTransfer), cts.Token);
        Assert.Equal(cts.Token, repository.LastCancellationToken);
    }

    [Fact]
    public async Task GetPayment_ReturnsPaymentFromRepository()
    {
        var repository = new FakePaymentRepository { StoredPayment = CreatePayment() };
        var result = await new GetPaymentUseCase(repository).HandleAsync(new GetPaymentQuery(repository.StoredPayment.Id));
        Assert.NotNull(result);
        Assert.Equal(repository.StoredPayment.Id, result.Id);
        Assert.Equal(repository.StoredPayment.Amount.Value, result.Amount);
        Assert.Equal(repository.StoredPayment.Id, repository.LastRequestedId);
    }

    [Fact]
    public async Task GetPayment_ReturnsNullWhenNotFound()
    {
        var repository = new FakePaymentRepository();
        var result = await new GetPaymentUseCase(repository).HandleAsync(new GetPaymentQuery(Guid.NewGuid()));
        Assert.Null(result);
    }

    [Fact]
    public async Task GetPayment_NullQuery_Throws()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() =>
            new GetPaymentUseCase(new FakePaymentRepository()).HandleAsync(null!));
    }

    [Fact]
    public async Task PayForOrder_Success_UpdatesPaymentAndNotifiesBothPorts()
    {
        var payment = CreatePayment();
        var repository = new FakePaymentRepository { StoredPayment = payment };
        var processor = new FakePaymentProcessor(true);
        var email = new FakeEmailSender();
        var kitchen = new FakeKitchenSender();
        var useCase = CreatePayUseCase(repository, processor, email, kitchen);

        var result = await useCase.HandleAsync(new PayForOrderCommand(payment.Id));

        Assert.Same(payment, result);
        Assert.Equal(PaymentStatus.Successful, result.Status);
        Assert.Same(payment, repository.UpdatedPayment);
        Assert.Same(payment, processor.ProcessedPayment);
        Assert.NotNull(email.SentEvent);
        Assert.NotNull(kitchen.SentEvent);
        Assert.Equal(payment.Id, email.SentEvent!.PaymentId);
        Assert.Equal(payment.OrderId, kitchen.SentEvent!.OrderId);
        Assert.Empty(payment.DomainEvents);
    }

    [Fact]
    public async Task PayForOrder_Failure_UpdatesPaymentWithoutSuccessNotifications()
    {
        var payment = CreatePayment();
        var repository = new FakePaymentRepository { StoredPayment = payment };
        var email = new FakeEmailSender();
        var kitchen = new FakeKitchenSender();

        var result = await CreatePayUseCase(repository, new FakePaymentProcessor(false), email, kitchen)
            .HandleAsync(new PayForOrderCommand(payment.Id));

        Assert.Equal(PaymentStatus.Failed, result.Status);
        Assert.Same(payment, repository.UpdatedPayment);
        Assert.Null(email.SentEvent);
        Assert.Null(kitchen.SentEvent);
        Assert.Empty(payment.DomainEvents);
    }

    [Fact]
    public async Task PayForOrder_MissingPayment_ThrowsKeyNotFound()
    {
        var useCase = CreatePayUseCase(new FakePaymentRepository(), new FakePaymentProcessor(true), new FakeEmailSender(), new FakeKitchenSender());
        await Assert.ThrowsAsync<KeyNotFoundException>(() => useCase.HandleAsync(new PayForOrderCommand(Guid.NewGuid())));
    }

    [Theory]
    [InlineData(PaymentStatus.Failed)]
    [InlineData(PaymentStatus.Successful)]
    public async Task PayForOrder_NonPendingPayment_ThrowsWithoutProcessing(PaymentStatus status)
    {
        var payment = CreatePayment();
        payment.TransitionStatus(status);
        var repository = new FakePaymentRepository { StoredPayment = payment };
        var processor = new FakePaymentProcessor(true);
        var useCase = CreatePayUseCase(repository, processor, new FakeEmailSender(), new FakeKitchenSender());

        await Assert.ThrowsAsync<InvalidOperationException>(() => useCase.HandleAsync(new PayForOrderCommand(payment.Id)));
        Assert.Null(processor.ProcessedPayment);
        Assert.Null(repository.UpdatedPayment);
    }

    [Fact]
    public async Task PayForOrder_NullCommand_Throws()
    {
        var useCase = CreatePayUseCase(new FakePaymentRepository(), new FakePaymentProcessor(true), new FakeEmailSender(), new FakeKitchenSender());
        await Assert.ThrowsAsync<ArgumentNullException>(() => useCase.HandleAsync(null!));
    }

    [Fact]
    public async Task PayForOrder_PassesCancellationTokenToProcessorAndRepository()
    {
        var payment = CreatePayment();
        var repository = new FakePaymentRepository { StoredPayment = payment };
        var processor = new FakePaymentProcessor(false);
        using var cts = new CancellationTokenSource();

        await CreatePayUseCase(repository, processor, new FakeEmailSender(), new FakeKitchenSender())
            .HandleAsync(new PayForOrderCommand(payment.Id), cts.Token);

        Assert.Equal(cts.Token, processor.LastCancellationToken);
        Assert.Equal(cts.Token, repository.LastCancellationToken);
    }

    [Fact]
    public async Task PaymentSucceededPolicy_SendsEmailAndKitchenNotification()
    {
        var paymentEvent = new PaymentSucceededEvent(Guid.NewGuid(), Guid.NewGuid());
        var email = new FakeEmailSender();
        var kitchen = new FakeKitchenSender();
        using var cts = new CancellationTokenSource();

        await new PaymentSucceededPolicy(email, kitchen).HandleAsync(paymentEvent, cts.Token);

        Assert.Same(paymentEvent, email.SentEvent);
        Assert.Same(paymentEvent, kitchen.SentEvent);
        Assert.Equal(cts.Token, email.LastCancellationToken);
        Assert.Equal(cts.Token, kitchen.LastCancellationToken);
    }

    [Fact]
    public async Task PaymentSucceededPolicy_NullEvent_Throws()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() =>
            new PaymentSucceededPolicy(new FakeEmailSender(), new FakeKitchenSender()).HandleAsync(null!));
    }

    private static PayForOrderUseCase CreatePayUseCase(
        FakePaymentRepository repository,
        FakePaymentProcessor processor,
        FakeEmailSender email,
        FakeKitchenSender kitchen) =>
        new(new FakePaymentUnitOfWork(repository), processor, new PaymentSucceededPolicy(email, kitchen));

    private sealed class FakePaymentRepository : IPaymentRepository, IGetPayment
    {
        public Payment? StoredPayment { get; set; }
        public Payment? AddedPayment { get; private set; }
        public Payment? UpdatedPayment { get; private set; }
        public int AddCalls { get; private set; }
        public Guid? LastRequestedId { get; private set; }
        public CancellationToken LastCancellationToken { get; private set; }

        public Task<Payment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            LastRequestedId = id;
            LastCancellationToken = cancellationToken;
            return Task.FromResult(StoredPayment?.Id == id ? StoredPayment : null);
        }

        public Task<PaymentData?> Fetch(Guid paymentId, CancellationToken cancellationToken = default)
        {
            LastRequestedId = paymentId;
            LastCancellationToken = cancellationToken;
            var payment = StoredPayment?.Id == paymentId ? StoredPayment : null;
            return Task.FromResult(payment is null
                ? null
                : new PaymentData
                {
                    Id = payment.Id,
                    OrderId = payment.OrderId,
                    Amount = payment.Amount.Value,
                    Method = payment.Method,
                    Status = payment.Status
                });
        }

        public Task AddAsync(Payment payment, CancellationToken cancellationToken = default)
        {
            AddedPayment = payment;
            StoredPayment = payment;
            AddCalls++;
            LastCancellationToken = cancellationToken;
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Payment payment, CancellationToken cancellationToken = default)
        {
            UpdatedPayment = payment;
            LastCancellationToken = cancellationToken;
            return Task.CompletedTask;
        }
    }

    private sealed class FakePaymentUnitOfWork(FakePaymentRepository repository) : IPaymentUnitOfWork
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

    private sealed class FakePaymentProcessor(bool successful) : IPaymentProcessor
    {
        public Payment? ProcessedPayment { get; private set; }
        public CancellationToken LastCancellationToken { get; private set; }
        public Task<bool> TryProcessPaymentAsync(Payment payment, CancellationToken cancellationToken = default)
        {
            ProcessedPayment = payment;
            LastCancellationToken = cancellationToken;
            return Task.FromResult(successful);
        }
    }

    private sealed class FakeEmailSender : IPaymentConfirmationEmailSender
    {
        public PaymentSucceededEvent? SentEvent { get; private set; }
        public CancellationToken LastCancellationToken { get; private set; }
        public Task SendPaymentConfirmationAsync(PaymentSucceededEvent payment, CancellationToken cancellationToken = default)
        {
            SentEvent = payment;
            LastCancellationToken = cancellationToken;
            return Task.CompletedTask;
        }
    }

    private sealed class FakeKitchenSender : IKitchenOrderSender
    {
        public PaymentSucceededEvent? SentEvent { get; private set; }
        public CancellationToken LastCancellationToken { get; private set; }
        public Task SendOrderToKitchenAsync(PaymentSucceededEvent payment, CancellationToken cancellationToken = default)
        {
            SentEvent = payment;
            LastCancellationToken = cancellationToken;
            return Task.CompletedTask;
        }
    }
}
