using FrituurApp.Payments.Infrastructure.Persistence.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Configuration.Vendors;

public sealed class PostgresQueryDbContext(
    IConfiguration configuration
) : PaymentsQueryDbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql(BuildConnectionString());
    }

    private string BuildConnectionString()
    {
        string connectionString = configuration.GetValue<string>("Payments:Database:ConnectionString")!;
        string username = configuration.GetValue<string>("Payments:Database:Username")!;
        string password = configuration.GetValue<string>("Payments:Database:Password")!;

        return connectionString.Replace("{username}", username).Replace("{password}", password);
    }
}