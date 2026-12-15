namespace FrituurApp.Tickets.Application.Tickets;

/// <summary>Maps to 409 Conflict through the shared GlobalExceptionHandler.</summary>
public sealed class TicketConflictException(string message) : InvalidOperationException(message)
{
}
