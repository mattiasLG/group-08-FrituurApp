using FrituurApp.Payments.Application.Ports;
using FrituurApp.Payments.Application.Policies;
using FrituurApp.Payments.Domain.Entities;
using FrituurApp.Payments.Domain.Enums;
using FrituurApp.Payments.Domain.Events;
using FrituurApp.Payments.Domain.Repositories;

namespace FrituurApp.Payments.Application.UseCases.PayForOrder;

public sealed class PayForOrderUseCase(
    IPaymentRepository repository,
    IPaymentProcessor paymentProcessor,
    PaymentSucceededPolicy paymentSucceededPolicy)
{
    public async Task<Payment> HandleAsync(
        PayForOrderCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var payment = await repository.GetByIdAsync(command.PaymentId, cancellationToken)
            ?? throw new KeyNotFoundException($"Payment '{command.PaymentId}' was not found.");

        if (payment.Status != PaymentStatus.Pending)
            throw new InvalidOperationException("Only pending payments can be processed.");

        var successful = await paymentProcessor.TryProcessPaymentAsync(
            payment,
            cancellationToken);

        payment.TransitionStatus(
            successful ? PaymentStatus.Successful : PaymentStatus.Failed);

        await repository.UpdateAsync(payment, cancellationToken);

        if (successful)
        {
            var succeededEvent = payment.DomainEvents
                .OfType<PaymentSucceededEvent>()
                .Single();

            await paymentSucceededPolicy.HandleAsync(succeededEvent, cancellationToken);
            payment.ClearDomainEvents();
        }

        return payment;
    }
}
