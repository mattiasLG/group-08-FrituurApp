using FrituurApp.Shared.Exceptions;
using FrituurApp.Tickets.Application.Contracts.Ports;
using FrituurApp.Tickets.Domain.Tickets;

namespace FrituurApp.Tickets.Application.Tickets;

/// <summary>Shared steps of the open and close use cases.</summary>
internal static class TicketGuard
{
    public static async Task<Ticket> Load(ITicketsUnitOfWork uow, Guid ticketId)
    {
        return (await uow.Repo<ITicketRepository>().ById(new TicketId(ticketId)))
            .OrElseThrow(() => new NotFoundException($"Ticket {ticketId} was not found."));
    }

    public static void EnsureExpectedVersion(Ticket ticket, int expectedVersion)
    {
        if (ticket.Version != expectedVersion)
            throw new TicketConflictException(
                $"Ticket {ticket.Id.Value} has version {ticket.Version}, not {expectedVersion}."
            );
    }

    public static void ChangeStatus(Action change)
    {
        try
        {
            change();
        }
        catch (TicketDomainException exception)
        {
            throw new TicketConflictException(exception.Message);
        }
    }
}
