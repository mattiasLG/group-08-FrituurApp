using FrituurApp.Communication.Wolverine.Events.Payments;
using FrituurApp.Payments.Domain.Events;
using Microsoft.Extensions.Logging;
using Wolverine;

namespace FrituurApp.Payments.Infrastructure.Messaging.IntegrationEvents.IntegrationHandlers;

public sealed class PublishOrderCreatedHandler(
    IMessageBus bus,
    ILogger<PublishOrderCreatedHandler> logger)
    : IntegrationEventHandler<PaymentCreatedEvent, PaymentCreated>(
        bus,
        logger)
{
    protected override PaymentCreated Map(PaymentCreatedEvent domainEvent)
    {
        return new PaymentCreated(
            domainEvent.OrderId.Value
        );
    }
}