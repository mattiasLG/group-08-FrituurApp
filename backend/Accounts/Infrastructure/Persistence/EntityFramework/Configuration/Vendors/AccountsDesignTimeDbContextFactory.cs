using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace FrituurApp.Accounts.Infrastructure.Persistence.EntityFramework.Configuration.Vendors;

/// <summary>Only for 'dotnet ef migrations add': no database connection is opened.</summary>
public sealed class AccountsDesignTimeDbContextFactory : IDesignTimeDbContextFactory<PostgresAccountsDomainDbContext>
{
    public PostgresAccountsDomainDbContext CreateDbContext(string[] args)
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Database:ConnectionString"] = "Host=localhost;Database=design;Username={username};Password={password}",
                ["Database:Username"] = "design",
                ["Database:Password"] = "design"
            })
            .Build();

        return new PostgresAccountsDomainDbContext(configuration);
    }
}
