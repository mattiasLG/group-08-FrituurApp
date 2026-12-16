using FrituurApp.Payments.Application;
using FrituurApp.Payments.Infrastructure;
using FrituurApp.Payments.Infrastructure.Persistence.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Payments.Main;

public static class PaymentsModule
{
    public static IServiceCollection AddPaymentsModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        return services
            .AddPaymentsApplication()
            .AddPaymentsInfrastructure(configuration);
    }

    public static async Task MigratePaymentsDatabaseAsync(this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<PaymentsDomainDbContext>();
        await dbContext.Database.MigrateAsync();
    }
}
