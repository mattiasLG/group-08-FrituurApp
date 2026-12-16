using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework.Configuration.Vendors;

public sealed class PostgresTicketsQueryDbContext(
    IConfiguration configuration
) : TicketsQueryDbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (optionsBuilder.IsConfigured)
            return;

        optionsBuilder.UseNpgsql(TicketsConnectionString.Build(configuration));
    }
}
