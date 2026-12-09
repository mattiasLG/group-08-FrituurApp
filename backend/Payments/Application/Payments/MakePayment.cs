using FrituurApp.Payments.Application.Contracts.Data;
using FrituurApp.Payments.Application.Contracts.Ports;
using FrituurApp.Payments.Domain.Payments;
using FrituurApp.Payments.Domain.Payments.ValueObjects;
using FrituurApp.Shared.Application.Contracts.Ports;

namespace FrituurApp.Payments.Application.Payments;

public sealed class MakePayment(
    IPaymentsUnitOfWork uow
) : IUseCase<MakePaymentInput, PaymentData>
{
    public async Task<PaymentData> Execute(MakePaymentInput input, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        Payment payment = Payment.Create(
            input.OrderId,
            input.Method,
            PaymentAmount.Create(input.Amount),
            input.CardNumber is null ? null : CardNumber.Create(input.CardNumber),
            input.Cvv is null ? null : Cvv.Create(input.Cvv),
            ToExpiryDate(input.ExpiryMonth, input.ExpiryYear));

        await uow.Save<IPaymentRepository>(payment, cancellationToken);
        await uow.Do(cancellationToken);

        return payment.ToData();
    }

    private static ExpiryDate? ToExpiryDate(int? month, int? year)
    {
        if (month is null && year is null)
            return null;

        if (month is null || year is null)
            throw new PaymentDomainException("Expiry month and year must be given together.");

        return ExpiryDate.Create(month.Value, year.Value);
    }
}
