using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Configuration;

/// <summary>Read-side DbContext: no change tracking, maps read models (Data records).</summary>
public abstract class QueryDbContext : DbContext
{
    protected QueryDbContext()
    {
        ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
    }

    protected QueryDbContext(DbContextOptions options) : base(options)
    {
        ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
    }
}
