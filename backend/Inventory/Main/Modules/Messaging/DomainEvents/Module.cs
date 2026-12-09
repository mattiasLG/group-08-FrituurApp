using FrituurApp.Shared.Infrastructure.Messaging.DomainEvents;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Inventory.Main.Modules.Messaging.DomainEvents;

public static class DomainEventModule
{
    public static IServiceCollection AddInventoryDomainEventModule(
        this IServiceCollection services,
        IConfiguration _configuration
    )
    {
        return services.AddDomainEventServices();
    }
}
