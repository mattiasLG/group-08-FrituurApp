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
using FrituurApp.Payments.Infrastructure.WebApi;
using FrituurApp.Payments.Infrastructure.WebApi.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace FrituurApp.Payments.Api.Tests;

public sealed class PaymentControllerTests
{
    [Fact]
    public async Task MakePayment_ValidCommand_ReturnsCreatedAndPublicResponse()
    {
        var repository = new FakePaymentRepository();
        var controller = CreatePaymentController(repository);
        var orderId = Guid.NewGuid();

        var action = await controller.MakePayment(
            new MakePaymentCommand(orderId, 15.75m, PaymentMethod.BankTransfer), CancellationToken.None);

        var created = Assert.IsType<CreatedAtActionResult>(action);
        var response = Assert.IsType<PaymentResponse>(created.Value);
        Assert.Equal(nameof(PaymentController.GetPayment), created.ActionName);
        Assert.Equal(orderId, response.OrderId);
        Assert.Equal(15.75m, response.Amount);
        Assert.Equal(PaymentMethod.BankTransfer, response.Method);
        Assert.Equal(PaymentStatus.Pending, response.Status);
        Assert.NotEqual(Guid.Empty, response.Id);
    }

    [Fact]
    public async Task MakePayment_InvalidCommand_ReturnsBadRequest()
    {
        var repository = new FakePaymentRepository();
        var controller = CreatePaymentController(repository);

        var action = await controller.MakePayment(
            new MakePaymentCommand(Guid.Empty, 0m, PaymentMethod.BankTransfer), CancellationToken.None);

        Assert.IsType<BadRequestObjectResult>(action);
        Assert.Null(repository.AddedPayment);
    }

    [Fact]
    public async Task GetPayment_ExistingPayment_ReturnsOkWithoutSensitiveCardData()
    {
        var repository = new FakePaymentRepository { StoredPayment = CreateCreditPayment() };
        var controller = CreatePaymentController(repository);

        var action = await controller.GetPayment(repository.StoredPayment.Id, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(action);
        var response = Assert.IsType<PaymentResponse>(ok.Value);
        Assert.Equal(repository.StoredPayment.Id, response.Id);
        Assert.Equal(repository.StoredPayment.OrderId, response.OrderId);
        Assert.Equal(19.95m, response.Amount);
        Assert.DoesNotContain(typeof(PaymentResponse).GetProperties(), property =>
            property.Name.Contains("Card", StringComparison.OrdinalIgnoreCase) ||
            property.Name.Contains("Cvv", StringComparison.OrdinalIgnoreCase) ||
            property.Name.Contains("Expiry", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task GetPayment_MissingPayment_ReturnsNotFound()
    {
        var repository = new FakePaymentRepository();
        var controller = CreatePaymentController(repository);
        var action = await controller.GetPayment(Guid.NewGuid(), CancellationToken.None);
        Assert.IsType<NotFoundResult>(action);
    }

    [Fact]
    public async Task ProcessPayment_SuccessfulPayment_ReturnsOkWithSuccessfulStatus()
    {
        var payment = CreateCreditPayment();
        var repository = new FakePaymentRepository { StoredPayment = payment };
        var email = new FakeEmailSender();
        var kitchen = new FakeKitchenSender();
        var controller = new ProcessPaymentController(new PayForOrderUseCase(
            new FakePaymentUnitOfWork(repository), new FakePaymentProcessor(true), new PaymentSucceededPolicy(email, kitchen)));

        var action = await controller.ProcessPayment(payment.Id, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(action);
        var response = Assert.IsType<PaymentResponse>(ok.Value);
        Assert.Equal(payment.Id, response.Id);
        Assert.Equal(PaymentStatus.Successful, response.Status);
        Assert.NotNull(email.SentEvent);
        Assert.NotNull(kitchen.SentEvent);
    }

    [Fact]
    public async Task ProcessPayment_FailedGatewayResult_ReturnsOkWithFailedStatus()
    {
        var payment = CreateCreditPayment();
        var repository = new FakePaymentRepository { StoredPayment = payment };
        var controller = new ProcessPaymentController(new PayForOrderUseCase(
            new FakePaymentUnitOfWork(repository), new FakePaymentProcessor(false),
            new PaymentSucceededPolicy(new FakeEmailSender(), new FakeKitchenSender())));

        var action = await controller.ProcessPayment(payment.Id, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(action);
        var response = Assert.IsType<PaymentResponse>(ok.Value);
        Assert.Equal(PaymentStatus.Failed, response.Status);
    }

    [Fact]
    public async Task ProcessPayment_UnknownPayment_ReturnsNotFound()
    {
        var controller = new ProcessPaymentController(new PayForOrderUseCase(
            new FakePaymentUnitOfWork(new FakePaymentRepository()), new FakePaymentProcessor(true),
            new PaymentSucceededPolicy(new FakeEmailSender(), new FakeKitchenSender())));

        var action = await controller.ProcessPayment(Guid.NewGuid(), CancellationToken.None);
        Assert.IsType<NotFoundResult>(action);
    }

    [Fact]
    public async Task ProcessPayment_NonPendingPayment_ReturnsConflict()
    {
        var payment = CreateCreditPayment();
        payment.TransitionStatus(PaymentStatus.Failed);
        var repository = new FakePaymentRepository { StoredPayment = payment };
        var controller = new ProcessPaymentController(new PayForOrderUseCase(
            new FakePaymentUnitOfWork(repository), new FakePaymentProcessor(true),
            new PaymentSucceededPolicy(new FakeEmailSender(), new FakeKitchenSender())));

        var action = await controller.ProcessPayment(payment.Id, CancellationToken.None);
        Assert.IsType<ConflictObjectResult>(action);
    }

    private static Payment CreateCreditPayment() => Payment.Create(
        Guid.NewGuid(), PaymentMethod.Credit, PaymentAmount.Create(19.95m),
        CardNumber.Create("4111111111111111"), Cvv.Create("123"), ExpiryDate.Create(12, 2099));

    private static PaymentController CreatePaymentController(FakePaymentRepository repository) =>
        new(new MakePaymentUseCase(new FakePaymentUnitOfWork(repository)), new GetPaymentUseCase(repository));

    private sealed class FakePaymentRepository : IPaymentRepository, IGetPayment
    {
        public Payment? StoredPayment { get; set; }
        public Payment? AddedPayment { get; private set; }
        public Task<Payment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(StoredPayment?.Id == id ? StoredPayment : null);
        public Task<PaymentData?> Fetch(Guid paymentId, CancellationToken cancellationToken = default)
        {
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
            return Task.CompletedTask;
        }
        public Task UpdateAsync(Payment payment, CancellationToken cancellationToken = default)
        {
            StoredPayment = payment;
            return Task.CompletedTask;
        }
    }

    private sealed class FakePaymentUnitOfWork(FakePaymentRepository repository) : IPaymentUnitOfWork
    {
        public Task Do() => Task.CompletedTask;
        public Task DoAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task Save<TRepository>(FrituurApp.Shared.Domain.IAggregateRoot aggregateRoot)
            where TRepository : FrituurApp.Shared.Domain.IRepository =>
            throw new NotSupportedException();
        public TRepository Repo<TRepository>()
            where TRepository : FrituurApp.Shared.Domain.IRepository =>
            (TRepository)(object)repository;
    }

    private sealed class FakePaymentProcessor(bool successful) : IPaymentProcessor
    {
        public Task<bool> TryProcessPaymentAsync(Payment payment, CancellationToken cancellationToken = default) =>
            Task.FromResult(successful);
    }

    private sealed class FakeEmailSender : IPaymentConfirmationEmailSender
    {
        public PaymentSucceededEvent? SentEvent { get; private set; }
        public Task SendPaymentConfirmationAsync(PaymentSucceededEvent payment, CancellationToken cancellationToken = default)
        {
            SentEvent = payment;
            return Task.CompletedTask;
        }
    }

    private sealed class FakeKitchenSender : IKitchenOrderSender
    {
        public PaymentSucceededEvent? SentEvent { get; private set; }
        public Task SendOrderToKitchenAsync(PaymentSucceededEvent payment, CancellationToken cancellationToken = default)
        {
            SentEvent = payment;
            return Task.CompletedTask;
        }
    }
}
