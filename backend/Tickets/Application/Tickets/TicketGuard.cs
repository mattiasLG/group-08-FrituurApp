using FrituurApp.Shared.Exceptions;
using FrituurApp.Tickets.Domain.Tickets;

namespace FrituurApp.Tickets.Application.Tickets;

/// <summary>Checks shared by the status-changing use cases of the kitchen screen.</summary>
internal static class TicketGuard
{
    public static void EnsureExpectedVersion(Ticket ticket, int expectedVersion)
    {
        if (ticket.Version != expectedVersion)
            throw new ConflictException(
                $"Ticket {ticket.Id.Value} has version {ticket.Version}, not {expectedVersion}.");
    }

    /// <summary>A refused status change means the screen is out of date: report it as a conflict (409).</summary>
    public static void ChangeStatus(Action change)
    {
        try
        {
            change();
        }
        catch (TicketDomainException exception)
        {
            throw new ConflictException(exception.Message);
        }
    }
}
