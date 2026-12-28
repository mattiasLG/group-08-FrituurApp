using System.Reflection;
using FrituurApp.Orders.Infrastructure.Messaging.IntegrationEvents.IntegrationHandlers;
using Wolverine;

namespace FrituurApp.Orders.Infrastructure.Messaging.IntegrationEvents;

public static class OrdersConfiguration
{
    public static void Configure(WolverineOptions options)
    {
        options.Discovery
            .IncludeType<PublishOrderCreatedHandler>()
            .IncludeType<OrderPendingPaymentHandler>()
            .IncludeType<WhenOrderReservationUpdateOrderStatusConsumer>()
            .IncludeType<WhenPaymentPayedUpdateOrderStatusConsumer>()
            .IncludeType<WhenPaymentCreatedSetOrderToPayingConsumer>();
    }
}