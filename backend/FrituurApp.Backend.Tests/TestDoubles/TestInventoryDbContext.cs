using FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace FrituurApp.Backend.Tests.TestDoubles;

internal sealed class TestInventoryDbContext(params IInterceptor[] interceptors) : InventoryDomainDbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) =>
        optionsBuilder.UseNpgsql(TestConfiguration.ConnectionString).AddInterceptors(interceptors);
}
