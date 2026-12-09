namespace FrituurApp.Tickets.Application.Exceptions;

public sealed class TicketConflictException : Exception
{
    public TicketConflictException(string message)
        : base(message) { }
}
