using FrituurApp.Orders.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Orders.Main.Modules.Persistence.EntityFramework;

public static class EFCoreServices
{
    public static IServiceCollection AddOrdersEFCoreServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        return services.AddOrdersInfrastructure(configuration);
    }
}
