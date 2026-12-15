using FrituurApp.Shared.Domain;

namespace FrituurApp.Tickets.Domain.Tickets;

public sealed class TicketDomainException(string message) : DomainException(message)
{
}
