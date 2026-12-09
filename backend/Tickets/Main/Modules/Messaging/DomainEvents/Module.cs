using FrituurApp.Shared.Infrastructure.Messaging.DomainEvents;
using FrituurApp.Tickets.Application.Contracts.Ports;
using FrituurApp.Tickets.Infrastructure.Messaging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Tickets.Main.Modules.Messaging.DomainEvents;

public static class DomainEventModule
{
    public static IServiceCollection AddTicketsDomainEventModule(
        this IServiceCollection services,
        IConfiguration _configuration
    )
    {
        return services
            .AddDomainEventServices()
            .AddScoped<ITicketStatusPublisher, LoggingTicketStatusPublisher>();
    }
}
