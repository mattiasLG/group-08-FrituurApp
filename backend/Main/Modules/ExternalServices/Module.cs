using FrituurApp.Payments.Main.Modules.ExternalServices;

namespace FrituurApp.Main.Modules.ExternalServices;

public static class ExternalServicesModule
{
    public static IServiceCollection AddExternalServicesModule(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        return services.AddPaymentsExternalServicesModule(configuration);
    }
}
