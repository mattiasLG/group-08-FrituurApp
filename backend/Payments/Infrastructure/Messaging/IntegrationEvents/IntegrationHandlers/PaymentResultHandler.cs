using FrituurApp.Communication.Wolverine.Events.Payments;
using FrituurApp.Payments.Domain.Events;
using Microsoft.Extensions.Logging;
using Wolverine;

namespace FrituurApp.Payments.Infrastructure.Messaging.IntegrationEvents.IntegrationHandlers;

public sealed class PaymentResultHandler(
    IMessageBus bus,
    ILogger<PaymentResultHandler> logger)
    : IntegrationEventHandler<PaymentResultEvent, PaymentPayedResult>(
        bus,
        logger)
{
    protected override PaymentPayedResult Map(PaymentResultEvent domainEvent)
    {
       return new PaymentPayedResult(
            domainEvent.OrderId.Value,
            domainEvent.IsSucceeded
        );
    }
}