using FrituurApp.Payments.Application.Contracts.Ports;
using FrituurApp.Payments.Domain.Payments.Events;
using FrituurApp.Shared.Application.Contracts.Ports;

namespace FrituurApp.Payments.Application.Payments;

/// <summary>Sends the confirmation email and hands the paid order to the kitchen.</summary>
public sealed class WhenPaymentSucceededNotifyCustomerAndKitchen(
    IPaymentConfirmationEmailSender emailSender,
    IKitchenOrderSender kitchenOrderSender
) : IPolicy<PaymentSucceeded>
{
    public async Task Execute(PaymentSucceeded domainEvent)
    {
        ArgumentNullException.ThrowIfNull(domainEvent);

        await Task.WhenAll(
            emailSender.SendPaymentConfirmation(domainEvent),
            kitchenOrderSender.SendOrderToKitchen(domainEvent));
    }
}
