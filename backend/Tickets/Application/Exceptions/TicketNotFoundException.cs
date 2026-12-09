namespace FrituurApp.Tickets.Application.Exceptions;

public sealed class TicketNotFoundException : Exception
{
    public Guid TicketId { get; }

    public TicketNotFoundException(Guid ticketId)
        : base($"Ticket {ticketId} was not found.")
    {
        TicketId = ticketId;
    }
}
