namespace FrituurApp.Tickets.Application.UseCases.OpenTicket;

public sealed record OpenTicketCommand(Guid TicketId, int ExpectedVersion);
