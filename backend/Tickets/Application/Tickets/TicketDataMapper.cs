using FrituurApp.Tickets.Application.Contracts.Data;
using FrituurApp.Tickets.Domain.Tickets;

namespace FrituurApp.Tickets.Application.Tickets;

public static class TicketDataMapper
{
    public static TicketData ToData(this Ticket ticket)
    {
        return new TicketData(
            ticket.Id.Value,
            ticket.OrderId,
            ticket.OrderNumber,
            ticket.Status.ToString(),
            ticket.Version,
            ticket.CreatedAtUtc,
            ticket.StartedAtUtc,
            ticket.CompletedAtUtc,
            [.. ticket.Items.Select(ToData)]
        );
    }

    private static TicketItemData ToData(TicketItem item)
    {
        return new TicketItemData(
            item.LineNumber,
            item.ProductId,
            new LocalizedTextData(item.NameNl, item.NameEn),
            item.Quantity,
            item.Portion,
            [.. item.Extras],
            [.. item.Without],
            item.Note
        );
    }
}
