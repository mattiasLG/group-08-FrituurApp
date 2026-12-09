using FrituurApp.Shared.Domain;

namespace FrituurApp.Tickets.Domain.Tickets;

/// <summary>A kitchen ticket business rule was violated.</summary>
public class TicketDomainException(string message) : DomainException(message);
