namespace FrituurApp.Tickets.Application.Tickets;

public sealed record CreateTicketFromPaymentInput(
    Guid OrderId,
    Guid PaymentId,
    int OrderNumber,
    IReadOnlyList<CreateTicketItemInput> Items
);
