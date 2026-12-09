using FrituurApp.Tickets.Application.Exceptions;
using FrituurApp.Tickets.Application.Ports;
using FrituurApp.Tickets.Domain.Repositories;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Repositories;
using Microsoft.EntityFrameworkCore;
using Npgsql;
namespace FrituurApp.Tickets.Infrastructure.Persistence;

public sealed class TicketsUnitOfWork : EfCoreUnitOfWork<TicketsDbContext>, ITicketsUnitOfWork
{
    public TicketsUnitOfWork(TicketsDbContext context, ITicketRepository repository) : base(context) => Register(repository);
    public override async Task Do(CancellationToken cancellationToken = default)
    {
        try { await base.Do(cancellationToken); }
        catch (DbUpdateConcurrencyException)
        { throw new TicketConflictException("The ticket was changed by someone else. Reload and try again."); }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException
        { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "IX_tickets_OrderId" })
        { throw new TicketConflictException("This order already has a ticket."); }
    }
}
