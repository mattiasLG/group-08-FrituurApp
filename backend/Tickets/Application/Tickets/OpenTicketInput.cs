namespace FrituurApp.Tickets.Application.Tickets;

public sealed record OpenTicketInput(Guid TicketId, int ExpectedVersion);
