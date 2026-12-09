using FrituurApp.Tickets.Application.DTOs;
using FrituurApp.Tickets.Domain.Entities;
using FrituurApp.Tickets.Domain.ValueObjects;

namespace FrituurApp.Tickets.Application.Common;

public static class TicketMappings
{
    public static TicketDto ToDto(this Ticket ticket)
    {
        return new TicketDto(
            ticket.Id.Value,
            ticket.OrderId,
            ticket.OrderNumber,
            ticket.Status.ToString(),
            ticket.Version,
            ticket.CreatedAtUtc,
            ticket.StartedAtUtc,
            ticket.CompletedAtUtc,
            ticket.Items.Select(ToDto).ToList()
        );
    }

    private static TicketItemDto ToDto(TicketItem item)
    {
        return new TicketItemDto(
            item.LineNumber,
            item.ProductId,
            new LocalizedTextDto(item.NameNl, item.NameEn),
            item.Quantity,
            item.Portion,
            item.Extras.ToList(),
            item.Without.ToList(),
            item.Note
        );
    }
}
