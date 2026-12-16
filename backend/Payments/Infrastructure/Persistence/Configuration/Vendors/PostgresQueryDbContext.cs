using FrituurApp.Payments.Infrastructure.Persistence.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace FrituurApp.Payments.Infrastructure.Persistence.Configuration.Vendors;

public sealed class PostgresQueryDbContext(IConfiguration configuration)
    : PaymentsQueryDbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql(PaymentsConnectionString.Build(configuration));
    }
}
