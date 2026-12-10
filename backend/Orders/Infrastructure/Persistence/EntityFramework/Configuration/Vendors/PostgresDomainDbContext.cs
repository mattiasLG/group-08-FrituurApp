using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Interceptors;

namespace FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configuration.Vendors;

public sealed class PostgresDomainDbContext(
    IServiceProvider serviceProvider,
    IConfiguration configuration
) : OrderDomainDbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        PublishDomainEventsInterceptor publishDomainEventsInterceptor = serviceProvider.GetService<PublishDomainEventsInterceptor>()!;
        
        if (publishDomainEventsInterceptor is not null)
            optionsBuilder.AddInterceptors(publishDomainEventsInterceptor);

        optionsBuilder.UseNpgsql(BuildConnectionString());
    }

    private string BuildConnectionString()
    {
        string connectionString = configuration.GetValue<string>("Orders:Database:ConnectionString")!;
        string username = configuration.GetValue<string>("Orders:Database:Username")!;
        string password = configuration.GetValue<string>("Orders:Database:Password")!;

        return connectionString.Replace("{username}", username).Replace("{password}", password);
    }
}
