using FrituurApp.Accounts.Domain.Accounts;
using FrituurApp.Accounts.Infrastructure.Persistence.EntityFramework.Configuration.Domain;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Configuration;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Accounts.Infrastructure.Persistence.EntityFramework.Configuration;

public abstract class AccountsDomainDbContext : DomainDbContext
{
    public const string Schema = "accounts";

    public DbSet<Account> Accounts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.ApplyConfiguration(new AccountConfiguration());
        base.OnModelCreating(modelBuilder);
    }
}
