using FrituurApp.Inventory.Main.Modules.Messaging.DomainEvents;
using FrituurApp.Orders.Main.Modules.Messaging.DomainEvents;
using FrituurApp.Payments.Main.Modules.Messaging.DomainEvents;
using FrituurApp.Tickets.Main.Modules.Messaging.DomainEvents;

namespace FrituurApp.Main.Modules.Messaging.DomainEvents;

public static class DomainEventModule
{
    public static IServiceCollection AddDomainEventModule(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        return services
            .AddInventoryDomainEventModule(configuration)
            .AddOrdersDomainEventModule(configuration)
            .AddPaymentsDomainEventModule(configuration)
            .AddTicketsDomainEventModule(configuration);
    }
}
