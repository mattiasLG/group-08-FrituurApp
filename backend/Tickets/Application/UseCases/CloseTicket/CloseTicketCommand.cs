namespace FrituurApp.Tickets.Application.UseCases.CloseTicket;

public sealed record CloseTicketCommand(Guid TicketId, int ExpectedVersion);
