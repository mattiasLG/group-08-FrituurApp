using FrituurApp.Payments.Application.Contracts.Data;
using FrituurApp.Payments.Application.Contracts.Ports;
using FrituurApp.Payments.Domain.Payments;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Exceptions;

namespace FrituurApp.Payments.Application.Payments;

/// <summary>
/// Charges a pending payment. When it succeeds the aggregate raises <c>PaymentSucceeded</c>,
/// which is published after saving and handled by <see cref="WhenPaymentSucceededNotifyCustomerAndKitchen"/>.
/// </summary>
public sealed class PayForOrder(
    IPaymentsUnitOfWork uow,
    IPaymentProcessor paymentProcessor
) : IUseCase<PayForOrderInput, PaymentData>
{
    public async Task<PaymentData> Execute(PayForOrderInput input, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        Payment payment = (await uow.Repo<IPaymentRepository>().ById(new PaymentId(input.PaymentId), cancellationToken))
            .OrElseThrow(() => new NotFoundException($"Payment {input.PaymentId} was not found."));

        if (payment.Status != PaymentStatus.Pending)
            throw new ConflictException("Only pending payments can be processed.");

        bool successful = await paymentProcessor.TryProcessPayment(payment, cancellationToken);

        payment.TransitionStatus(successful ? PaymentStatus.Successful : PaymentStatus.Failed);

        await uow.Save<IPaymentRepository>(payment, cancellationToken);
        await uow.Do(cancellationToken);

        return payment.ToData();
    }
}
