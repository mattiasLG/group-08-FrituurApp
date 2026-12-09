using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Exceptions;
using FrituurApp.Tickets.Application.Contracts.Data;
using FrituurApp.Tickets.Application.Contracts.Ports;
using FrituurApp.Tickets.Domain.Tickets;

namespace FrituurApp.Tickets.Application.Tickets;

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

        if (ticket.Version != input.ExpectedVersion)
            throw new ConflictException(
                $"Ticket {ticket.Id.Value} has version {ticket.Version}, not {input.ExpectedVersion}.");

        try
        {
            ticket.Open(timeProvider.GetUtcNow().UtcDateTime);
        }
        catch (TicketDomainException exception)
        {
            throw new ConflictException(exception.Message);
        }

        await uow.Save<ITicketRepository>(ticket, cancellationToken);
        await uow.Do(cancellationToken);

        return ticket.ToData();
    }
}
