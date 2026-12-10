using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Interceptors;

namespace FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Configuration.Vendors;

public sealed class PostgresDomainDbContext(
    IServiceProvider serviceProvider,
    IConfiguration configuration
) : InventoryDomainDbContext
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
        string connectionString = configuration.GetValue<string>("Inventory:Database:ConnectionString")!;
        string username = configuration.GetValue<string>("Inventory:Database:Username")!;
        string password = configuration.GetValue<string>("Inventory:Database:Password")!;

        return connectionString.Replace("{username}", username).Replace("{password}", password);
    }
}
