using FrituurApp.Payments.Infrastructure.Messaging.IntegrationEvents.IntegrationHandlers;
using Wolverine;

namespace FrituurApp.Payments.Infrastructure.Messaging.IntegrationEvents;

public static class PaymentsConfiguration
{
    public static void Configure(WolverineOptions options)
    {
        options.Discovery
            .IncludeType<WhenOrderPendingPaymentMakePayment>()
            .IncludeType<PublishOrderCreatedHandler>();
    }
}