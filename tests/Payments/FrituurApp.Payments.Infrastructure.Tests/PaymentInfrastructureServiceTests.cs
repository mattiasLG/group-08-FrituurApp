using FrituurApp.Payments.Domain.Entities;
using FrituurApp.Payments.Domain.Enums;
using FrituurApp.Payments.Domain.Events;
using FrituurApp.Payments.Domain.ValueObjects;
using FrituurApp.Payments.Infrastructure.Messaging;
using FrituurApp.Payments.Infrastructure.Services;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace FrituurApp.Payments.Infrastructure.Tests;

public sealed class PaymentInfrastructureServiceTests
{
    private static Payment CreatePayment() => Payment.Create(
        Guid.NewGuid(), PaymentMethod.Credit, PaymentAmount.Create(10m),
        CardNumber.Create("4111111111111111"), Cvv.Create("123"), ExpiryDate.Create(12, 2099));

    [Fact]
    public async Task DummyProcessor_WithOneHundredPercentSuccess_ReturnsTrue()
    {
        var processor = new DummyPaymentProcessor(Options.Create(new PaymentProcessorOptions { SuccessRatePercent = 100 }));
        Assert.True(await processor.TryProcessPaymentAsync(CreatePayment()));
    }

    [Fact]
    public async Task DummyProcessor_WithZeroPercentSuccess_ReturnsFalse()
    {
        var processor = new DummyPaymentProcessor(Options.Create(new PaymentProcessorOptions { SuccessRatePercent = 0 }));
        Assert.False(await processor.TryProcessPaymentAsync(CreatePayment()));
    }

    [Fact]
    public async Task DummyProcessor_NullPayment_Throws()
    {
        var processor = new DummyPaymentProcessor(Options.Create(new PaymentProcessorOptions()));
        await Assert.ThrowsAsync<ArgumentNullException>(() => processor.TryProcessPaymentAsync(null!));
    }

    [Fact]
    public async Task DummyProcessor_CancelledToken_Throws()
    {
        var processor = new DummyPaymentProcessor(Options.Create(new PaymentProcessorOptions()));
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => processor.TryProcessPaymentAsync(CreatePayment(), cts.Token));
    }

    [Fact]
    public async Task QueuedKitchenSender_PublishesSamePaymentEvent()
    {
        var queue = new PaymentSucceededMessageQueue();
        var sender = new QueuedKitchenOrderSender(queue);
        var paymentEvent = new PaymentSucceededEvent(Guid.NewGuid(), Guid.NewGuid());

        await sender.SendOrderToKitchenAsync(paymentEvent);
        var received = await queue.Reader.ReadAsync();

        Assert.Same(paymentEvent, received);
    }

    [Fact]
    public async Task QueuedKitchenSender_NullEvent_Throws()
    {
        var sender = new QueuedKitchenOrderSender(new PaymentSucceededMessageQueue());
        await Assert.ThrowsAsync<ArgumentNullException>(() => sender.SendOrderToKitchenAsync(null!));
    }

    [Fact]
    public async Task QueuedKitchenSender_CancelledToken_Throws()
    {
        var sender = new QueuedKitchenOrderSender(new PaymentSucceededMessageQueue());
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            sender.SendOrderToKitchenAsync(new PaymentSucceededEvent(Guid.NewGuid(), Guid.NewGuid()), cts.Token));
    }

    [Fact]
    public async Task ConsoleEmailSender_AcceptsPaymentEvent()
    {
        var sender = new ConsolePaymentConfirmationEmailSender(NullLogger<ConsolePaymentConfirmationEmailSender>.Instance);
        await sender.SendPaymentConfirmationAsync(new PaymentSucceededEvent(Guid.NewGuid(), Guid.NewGuid()));
    }

    [Fact]
    public async Task ConsoleEmailSender_NullEvent_Throws()
    {
        var sender = new ConsolePaymentConfirmationEmailSender(NullLogger<ConsolePaymentConfirmationEmailSender>.Instance);
        await Assert.ThrowsAsync<ArgumentNullException>(() => sender.SendPaymentConfirmationAsync(null!));
    }

    [Fact]
    public async Task ConsoleEmailSender_CancelledToken_Throws()
    {
        var sender = new ConsolePaymentConfirmationEmailSender(NullLogger<ConsolePaymentConfirmationEmailSender>.Instance);
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            sender.SendPaymentConfirmationAsync(new PaymentSucceededEvent(Guid.NewGuid(), Guid.NewGuid()), cts.Token));
    }
}
