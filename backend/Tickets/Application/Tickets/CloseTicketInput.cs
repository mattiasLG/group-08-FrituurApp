namespace FrituurApp.Tickets.Application.Tickets;

public sealed record CloseTicketInput(Guid TicketId, int ExpectedVersion);
