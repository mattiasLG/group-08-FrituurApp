using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configuration.Vendors;

public sealed class PostgresQueryDbContext(
    IConfiguration configuration
) : OrderQueryDbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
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