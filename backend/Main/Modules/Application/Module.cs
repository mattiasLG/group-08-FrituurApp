using FrituurApp.Inventory.Main.Modules.Application;
using FrituurApp.Orders.Main.Modules.Application;

namespace FrituurApp.Main.Modules.Application;

public static class ApplicationModule
{
    public static IServiceCollection AddApplicationModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddInventoryApplicationModule(configuration);
        services.AddOrdersApplicationModule();
        services.AddPaymentApplicationModule();

        return services;
    }

    public static void PrintAllDependecies(
        this WebApplicationBuilder builder
    )
    {
        foreach (var service in builder.Services)
        {
            Console.WriteLine(
                $"Service: {service.ServiceType.FullName} | " +
                $"Implementation: {service.ImplementationType?.FullName} | " +
                $"Lifetime: {service.Lifetime}"
            );
        }
    }
}
