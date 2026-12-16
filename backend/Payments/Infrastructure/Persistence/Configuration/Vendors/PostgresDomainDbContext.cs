using FrituurApp.Payments.Infrastructure.Persistence.Configuration;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Interceptors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Payments.Infrastructure.Persistence.Configuration.Vendors;

public sealed class PostgresDomainDbContext(
    IServiceProvider serviceProvider,
    IConfiguration configuration)
    : PaymentsDomainDbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        PublishDomainEventsInterceptor? interceptor =
            serviceProvider.GetService<PublishDomainEventsInterceptor>();

        if (interceptor is not null)
            optionsBuilder.AddInterceptors(interceptor);

        optionsBuilder.UseNpgsql(
            PaymentsConnectionString.Build(configuration),
            npgsql => npgsql.MigrationsHistoryTable(
                "__EFMigrationsHistory",
                PaymentsDomainDbContext.Schema));
    }
}
