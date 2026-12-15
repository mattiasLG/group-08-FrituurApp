using FrituurApp.Communication.Wolverine;
using FrituurApp.Inventory.Infrastructure.Messaging.DomainEvents;
using FrituurApp.Shared.Domain.DomainEvents;

namespace FrituurApp.Main.Modules.Messaging.DomainEvents;

public static class DomainEventModule
{
    public static IServiceCollection AddDomainEventModule(
        this IServiceCollection services,
        IConfiguration _configuration
    )
    {
        return services
            .RegisterDomainEventPublisher();
    }
    
    private static IServiceCollection RegisterDomainEventPublisher(this IServiceCollection services)
    {
        return services.AddScoped<IDomainEventPublisher,WolverineDomainEventPublisher>();;
    }
}