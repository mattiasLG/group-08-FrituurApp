using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Interceptors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Configuration.Vendors;

public sealed class PostgresDomainDbContext(
    IServiceProvider serviceProvider,
    IConfiguration configuration
) : InventoryDomainDbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        PublishDomainEventsInterceptor? publishDomainEventsInterceptor =
            serviceProvider.GetService<PublishDomainEventsInterceptor>();

        if (publishDomainEventsInterceptor is not null)
            optionsBuilder.AddInterceptors(publishDomainEventsInterceptor);

        optionsBuilder.UseNpgsql(configuration.BuildConnectionString());
    }
}
