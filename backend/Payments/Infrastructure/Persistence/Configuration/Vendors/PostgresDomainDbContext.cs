using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Interceptors;

namespace FrituurApp.Payments.Infrastructure.Persistence.Configuration.Vendors;

public sealed class PostgresDomainDbContext(
    PublishDomainEventsInterceptor publishDomainEventsInterceptor,
    IConfiguration configuration
) : PaymentsDomainDbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.AddInterceptors(publishDomainEventsInterceptor);
        optionsBuilder.UseNpgsql(BuildConnectionString());
    }

    private string BuildConnectionString()
    {
        string connectionString = configuration.GetValue<string>("Payments:Database:ConnectionString")!;
        string username = configuration.GetValue<string>("Payments:Database:Username")!;
        string password = configuration.GetValue<string>("Payments:Database:Password")!;

        return connectionString
            .Replace("{username}", username)
            .Replace("{password}", password);
    }
}