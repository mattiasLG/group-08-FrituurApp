using FrituurApp.Payments.Domain.Entities;
using FrituurApp.Payments.Domain.Repositories;
using FrituurApp.Payments.Domain.ValueObjects;
using FrituurApp.Payments.Application.Ports;
using Microsoft.Extensions.Logging;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Domain;

namespace FrituurApp.Payments.Application.UseCases.MakePayment;

public sealed record MakePaymentOutput(
    Guid PaymentId,
    Guid OrderId,
    string PaymentMethod,
    decimal Amount,
    string Status
);

public sealed class MakePaymentUseCase(
    IPaymentUnitOfWork unitOfWork,
    ILogger<MakePaymentUseCase> logger
) : IUseCase<MakePaymentCommand, MakePaymentOutput>
{
    public async Task<MakePaymentOutput> Execute(
        MakePaymentCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);

        logger.LogInformation("Creating new Payment");

        Payment payment = Payment.Create(
            EntityId.New<OrderId>(command.OrderId),
            command.Method,
            PaymentAmount.Create(command.Amount),
            command.CardNumber is null
                ? null
                : CardNumber.Create(command.CardNumber),
            command.Cvv is null
                ? null
                : Cvv.Create(command.Cvv),
            command.ExpiryMonth is null && command.ExpiryYear is null
                ? null
                : ExpiryDate.Create(
                    command.ExpiryMonth
                        ?? throw new ArgumentException(
                            "Expiry month is required.",
                            nameof(command)),
                    command.ExpiryYear
                        ?? throw new ArgumentException(
                            "Expiry year is required.",
                            nameof(command)))
        );

        await unitOfWork.Save<IPaymentRepository>(payment);
        await unitOfWork.Do();

        logger.LogInformation(
            "Payment created successfully with ID {PaymentId}",
            payment.Id.Value
        );

        return new MakePaymentOutput(
            PaymentId: payment.Id.Value,
            OrderId: payment.OrderId.Value,
            PaymentMethod: payment.Method.State.ToString(),
            Amount: payment.Amount.Value,
            Status: payment.Status.State.ToString()
        );
    }
}
