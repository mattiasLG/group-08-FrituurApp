using FrituurApp.Payments.Application.Contracts.Ports;
using FrituurApp.Payments.Infrastructure.Messaging;
using FrituurApp.Shared.Infrastructure.Messaging.DomainEvents;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Payments.Main.Modules.Messaging.DomainEvents;

public static class DomainEventModule
{
    public static IServiceCollection AddPaymentsDomainEventModule(
        this IServiceCollection services,
        IConfiguration _configuration
    )
    {
        services.AddDomainEventServices();

        services.AddSingleton<PaymentSucceededMessageQueue>();
        services.AddScoped<IKitchenOrderSender, QueuedKitchenOrderSender>();
        services.AddHostedService<PaymentSucceededMessageWorker>();

        return services;
    }
}
