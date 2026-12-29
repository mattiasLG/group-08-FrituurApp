using FrituurApp.Payments.Application.Ports;
using FrituurApp.Payments.Domain.Entities;
using FrituurApp.Payments.Domain.Repositories;
using FrituurApp.Payments.Domain.ValueObjects;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Payments.Application.Payments;

public sealed record CreatePaymentInput(
    Guid OrderId,
    decimal Amount
);

public sealed class CreatePayment(
    IPaymentUnitOfWork uow,
    ILogger<CreatePayment> logger
) : IUseCase<CreatePaymentInput, Guid>
{
    public async Task<Guid> Execute(CreatePaymentInput input)
    {
        logger.LogInformation(
            "Creating Payment for Order {OrderId}",
            input.OrderId
        );

        Payment payment = Payment.Create(
            new OrderId(input.OrderId),
            PaymentAmount.Create(input.Amount)
        );

        await uow.Save<IPaymentRepository>(payment);
        await uow.Do();

        logger.LogInformation(
            "Payment created successfully with ID {PaymentId} for Order {OrderId}",
            payment.Id.Value,
            payment.OrderId.Value
        );

        return payment.Id.Value;
    }
}