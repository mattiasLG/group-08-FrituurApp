using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Tickets.Application.Contracts.Data;
using FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework.Configuration.Data;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework.Configuration;

/// <summary>Read side of Tickets: maps <see cref="TicketData"/> onto the tables owned by <see cref="TicketsDbContext"/>.</summary>
public sealed class TicketsQueryDbContext(DbContextOptions<TicketsQueryDbContext> options) : QueryDbContext(options)
{
    public DbSet<TicketData> Tickets => Set<TicketData>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(TicketsDbContext.Schema);
        modelBuilder.ApplyConfiguration(new TicketDataConfiguration());
    }
}
