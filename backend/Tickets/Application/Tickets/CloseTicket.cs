using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Exceptions;
using FrituurApp.Tickets.Application.Contracts.Data;
using FrituurApp.Tickets.Application.Contracts.Ports;
using FrituurApp.Tickets.Domain.Tickets;

namespace FrituurApp.Tickets.Application.Tickets;

/// <summary>The kitchen finishes a ticket (Preparing → Done).</summary>
public sealed class CloseTicket(
    ITicketsUnitOfWork uow,
    TimeProvider timeProvider
) : IUseCase<CloseTicketInput, TicketData>
{
    public async Task<TicketData> Execute(CloseTicketInput input, CancellationToken cancellationToken = default)
    {
        Ticket ticket = (await uow.Repo<ITicketRepository>().ById(new TicketId(input.TicketId), cancellationToken))
            .OrElseThrow(() => new NotFoundException($"Ticket {input.TicketId} was not found."));

        // Repeating the same action is harmless: return the current state.
        if (ticket.Status == TicketStatus.Done)
            return ticket.ToData();

        TicketGuard.EnsureExpectedVersion(ticket, input.ExpectedVersion);
        TicketGuard.ChangeStatus(() => ticket.Close(timeProvider.GetUtcNow().UtcDateTime));

        await uow.Save<ITicketRepository>(ticket, cancellationToken);
        await uow.Do(cancellationToken);

        return ticket.ToData();
    }
}
