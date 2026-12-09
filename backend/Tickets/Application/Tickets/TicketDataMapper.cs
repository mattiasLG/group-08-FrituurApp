using FrituurApp.Tickets.Application.Contracts.Data;
using FrituurApp.Tickets.Domain.Tickets;
using FrituurApp.Tickets.Domain.Tickets.ValueObjects;

namespace FrituurApp.Tickets.Application.Tickets;

/// <summary>Maps the aggregate to its read model, so commands can return the new state.</summary>
public static class TicketDataMapper
{
    public static TicketData ToData(this Ticket ticket) => new()
    {
        Id = ticket.Id.Value,
        OrderId = ticket.OrderId,
        OrderNumber = ticket.OrderNumber,
        Status = ticket.Status.ToString(),
        Version = ticket.Version,
        CreatedAtUtc = ticket.CreatedAtUtc,
        StartedAtUtc = ticket.StartedAtUtc,
        CompletedAtUtc = ticket.CompletedAtUtc,
        Items = [.. ticket.Items.Select(ToData)]
    };

    private static TicketItemData ToData(TicketItem item) => new()
    {
        LineNumber = item.LineNumber,
        ProductId = item.ProductId,
        Name = new LocalizedTextData { Nl = item.NameNl, En = item.NameEn },
        Quantity = item.Quantity,
        Portion = item.Portion,
        Extras = [.. item.Extras],
        Without = [.. item.Without],
        Note = item.Note
    };
}
