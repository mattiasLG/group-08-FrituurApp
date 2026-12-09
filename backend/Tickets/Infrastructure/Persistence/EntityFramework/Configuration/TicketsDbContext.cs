using System.Reflection;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Tickets.Domain.Tickets;
using FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework.Configuration.Domain;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework.Configuration;

/// <summary>Write side of Tickets: maps the <see cref="Ticket"/> aggregate. Owns the migrations.</summary>
public sealed class TicketsDbContext(DbContextOptions<TicketsDbContext> options) : DomainDbContext(options)
{
    public const string Schema = "tickets";

    public DbSet<Ticket> Tickets => Set<Ticket>();

    protected override Assembly DomainAssembly => typeof(Ticket).Assembly;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.ApplyConfiguration(new TicketConfiguration());
    }
}
