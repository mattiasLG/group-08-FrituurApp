using FrituurApp.Payments.Domain.Entities;
using FrituurApp.Payments.Domain.Repositories;
using FrituurApp.Payments.Domain.ValueObjects;
using FrituurApp.Payments.Application.Ports;

namespace FrituurApp.Payments.Application.UseCases.MakePayment;

public sealed class MakePaymentUseCase(IPaymentUnitOfWork unitOfWork)
{
    public async Task<Payment> HandleAsync(
        MakePaymentCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var payment = Payment.Create(
            command.OrderId,
            command.Method,
            PaymentAmount.Create(command.Amount),
            command.CardNumber is null ? null : CardNumber.Create(command.CardNumber),
            command.Cvv is null ? null : Cvv.Create(command.Cvv),
            command.ExpiryMonth is null && command.ExpiryYear is null
                ? null
                : ExpiryDate.Create(
                    command.ExpiryMonth
                        ?? throw new ArgumentException("Expiry month is required.", nameof(command)),
                    command.ExpiryYear
                        ?? throw new ArgumentException("Expiry year is required.", nameof(command))));

        await unitOfWork.Repo<IPaymentRepository>().AddAsync(payment, cancellationToken);
        await unitOfWork.DoAsync(cancellationToken);

        return payment;
    }
}
