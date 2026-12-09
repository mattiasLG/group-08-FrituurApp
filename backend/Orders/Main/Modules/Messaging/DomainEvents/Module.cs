using FrituurApp.Shared.Infrastructure.Messaging.DomainEvents;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Orders.Main.Modules.Messaging.DomainEvents;

public static class DomainEventModule
{
    public static IServiceCollection AddOrdersDomainEventModule(
        this IServiceCollection services,
        IConfiguration _configuration
    )
    {
        return services.AddDomainEventServices();
    }
}
