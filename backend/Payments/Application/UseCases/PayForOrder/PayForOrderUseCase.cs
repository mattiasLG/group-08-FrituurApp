using FrituurApp.Payments.Application.Ports;
using FrituurApp.Payments.Application.Policies;
using FrituurApp.Payments.Domain.Entities;
using FrituurApp.Payments.Domain.Enums;
using FrituurApp.Payments.Domain.Events;
using FrituurApp.Payments.Domain.Repositories;
using FrituurApp.Shared.Exceptions;
using Microsoft.Extensions.Logging;
using FrituurApp.Shared.Application.Contracts.Ports;


namespace FrituurApp.Payments.Application.UseCases.PayForOrder;

public sealed record PayForOrderOutput(
    Guid PaymentId,
    Guid OrderId,
    string PaymentMethod,
    decimal Amount,
    string Status
);

public sealed class PayForOrderUseCase(
    IPaymentUnitOfWork unitOfWork,
    IPaymentProcessor paymentProcessor,
    PaymentSucceededPolicy paymentSucceededPolicy,
    ILogger<PayForOrderUseCase> logger
) : IUseCase<PayForOrderCommand, PayForOrderOutput>
{
    public async Task<PayForOrderOutput> Execute(PayForOrderCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);

        logger.LogInformation(
            "Processing payment {PaymentId}",
            command.PaymentId
        );

        IPaymentRepository repository =
            unitOfWork.Repo<IPaymentRepository>();

        Payment payment = (await repository.ById(
            new PaymentId(command.PaymentId)
        )).OrElseThrow(() => new NotFoundException(
            $"Payment with ID {command.PaymentId} not found."
        ));

        if (payment.Status.State != PaymentStatusState.Pending)
        {
            throw new InvalidOperationException(
                "Only pending payments can be processed."
            );
        }

        bool successful = await paymentProcessor.TryProcessPaymentAsync(
            payment
        );

        payment.TransitionStatus(
            successful
                ? PaymentStatus.Successful()
                : PaymentStatus.Failed()
        );

        // Persist payment changes.
        await unitOfWork.Save<IPaymentRepository>(payment);
        await unitOfWork.Do();

        logger.LogInformation(
            "Payment {PaymentId} processed with status {Status}",
            payment.Id.Value,
            payment.Status.State
        );

        // Handle domain events after persistence.
        if (successful)
        {
            PaymentSucceededEvent succeededEvent = payment.DomainEvents
                .OfType<PaymentSucceededEvent>()
                .Single();

            await paymentSucceededPolicy.HandleAsync(
                succeededEvent,
                CancellationToken.None
            );

            payment.ClearDomainEvents();
        }

        return new PayForOrderOutput(
            PaymentId: payment.Id.Value,
            OrderId: payment.OrderId.Value,
            PaymentMethod: payment.Method.State.ToString(),
            Amount: payment.Amount.Value,
            Status: payment.Status.State.ToString()
        );
    }
}
