using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace FrituurApp.Accounts.Infrastructure.Persistence.EntityFramework.Configuration.Vendors;

public sealed class PostgresAccountsDomainDbContext(
    IConfiguration configuration
) : AccountsDomainDbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (optionsBuilder.IsConfigured)
            return;

        optionsBuilder.UseNpgsql(
            AccountsConnectionString.Build(configuration),
            npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory", Schema)
        );
    }
}
