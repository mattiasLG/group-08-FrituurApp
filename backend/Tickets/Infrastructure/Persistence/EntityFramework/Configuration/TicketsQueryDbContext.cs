using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Tickets.Domain.Tickets;
using FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework.Configuration.Domain;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework.Configuration;

/// <summary>Read side: no tracking, same tables as the domain context.</summary>
public abstract class TicketsQueryDbContext : QueryDbContext
{
    public DbSet<Ticket> Tickets { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(TicketsDomainDbContext.Schema);
        modelBuilder.ApplyConfiguration(new TicketConfiguration());
        base.OnModelCreating(modelBuilder);
    }
}
