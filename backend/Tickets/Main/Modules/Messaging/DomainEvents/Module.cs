using FrituurApp.Tickets.Infrastructure.Messaging.DomainEvents;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Tickets.Main.Modules.Messaging.DomainEvents;

public static class TicketsDomainEventModule
{
    public static IServiceCollection AddTicketsDomainEventModule(this IServiceCollection services)
    {
        return services.AddScoped<TicketDomainEventDispatcher>();
    }
}
