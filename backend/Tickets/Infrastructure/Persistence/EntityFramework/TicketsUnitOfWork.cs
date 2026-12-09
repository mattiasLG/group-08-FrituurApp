using FrituurApp.Shared.Exceptions;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Repositories;
using FrituurApp.Tickets.Application.Contracts.Ports;
using FrituurApp.Tickets.Domain.Tickets;
using FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework.Configuration;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework;

public sealed class TicketsUnitOfWork : EfCoreUnitOfWork<TicketsDbContext>, ITicketsUnitOfWork
{
    public TicketsUnitOfWork(TicketsDbContext context, ITicketRepository ticketRepository) : base(context)
    {
        Register(ticketRepository);
    }

    public override async Task Do(CancellationToken cancellationToken = default)
    {
        try
        {
            await base.Do(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConflictException("The ticket was changed by someone else. Reload and try again.");
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: "IX_tickets_OrderId"
        })
        {
            throw new ConflictException("This order already has a ticket.");
        }
    }
}
