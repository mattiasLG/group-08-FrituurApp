using System.Reflection;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Configuration.Converters;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Configuration;

/// <summary>
/// Write-side DbContext. Adds conventions for strongly typed ids and
/// single-property value objects declared in <see cref="DomainAssembly"/>.
/// </summary>
public abstract class DomainDbContext : DbContext
{
    protected DomainDbContext()
    {
    }

    protected DomainDbContext(DbContextOptions options) : base(options)
    {
    }

    /// <summary>The domain assembly of the bounded context that owns this context.</summary>
    protected abstract Assembly DomainAssembly { get; }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        base.ConfigureConventions(configurationBuilder);

        EntityIdConverter.AddConventions(configurationBuilder, DomainAssembly);
        SinglePropertyValueObjectConverter.AddConventions(configurationBuilder, DomainAssembly);
    }
}
