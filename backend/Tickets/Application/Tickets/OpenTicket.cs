using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Exceptions;
using FrituurApp.Tickets.Application.Contracts.Data;
using FrituurApp.Tickets.Application.Contracts.Ports;
using FrituurApp.Tickets.Domain.Tickets;

namespace FrituurApp.Tickets.Application.Tickets;

/// <summary>The kitchen starts preparing a ticket (Waiting → Preparing).</summary>
public sealed class OpenTicket(
    ITicketsUnitOfWork uow,
    TimeProvider timeProvider
) : IUseCase<OpenTicketInput, TicketData>
{
    public async Task<TicketData> Execute(OpenTicketInput input, CancellationToken cancellationToken = default)
    {
        Ticket ticket = (await uow.Repo<ITicketRepository>().ById(new TicketId(input.TicketId), cancellationToken))
            .OrElseThrow(() => new NotFoundException($"Ticket {input.TicketId} was not found."));

        // Repeating the same action is harmless: return the current state.
        if (ticket.Status == TicketStatus.Preparing)
            return ticket.ToData();

        TicketGuard.EnsureExpectedVersion(ticket, input.ExpectedVersion);
        TicketGuard.ChangeStatus(() => ticket.Open(timeProvider.GetUtcNow().UtcDateTime));

        await uow.Save<ITicketRepository>(ticket, cancellationToken);
        await uow.Do(cancellationToken);

        return ticket.ToData();
    }
}
