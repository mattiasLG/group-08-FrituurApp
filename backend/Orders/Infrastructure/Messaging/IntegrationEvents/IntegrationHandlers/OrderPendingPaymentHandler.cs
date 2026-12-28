using FrituurApp.Communication.Wolverine.Events.Orders;
using FrituurApp.Orders.Domain.Orders.Events;
using Microsoft.Extensions.Logging;
using Wolverine;

namespace FrituurApp.Orders.Infrastructure.Messaging.IntegrationEvents;

public sealed class OrderPendingPaymentHandler(
    IMessageBus bus,
    ILogger<OrderPendingPaymentHandler> logger)
    : IntegrationEventHandler<OrderPendingPaymentEvent, OrderPendingPayment>(
        bus,
        logger)
{
    // Map the domain event to the integration event.
    protected override OrderPendingPayment Map(OrderPendingPaymentEvent domainEvent)
    {
        return new OrderPendingPayment(
            domainEvent.OrderId.Value,
            domainEvent.TotalAmount.Amount
        );
    }
}