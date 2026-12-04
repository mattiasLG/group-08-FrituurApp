namespace FrituurApp.Tickets.Domain.Exceptions;

public class TicketDomainException : Exception
{
    public TicketDomainException(string message) : base(message)
    {
    }
}