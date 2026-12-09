using FrituurApp.Tickets.Application.Contracts.Data;

namespace FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework.Queries;

/// <summary>SQL gives no order guarantee for owned rows; the kitchen expects items by line number.</summary>
internal static class TicketDataOrdering
{
    public static TicketData WithOrderedItems(TicketData ticket) =>
        ticket with { Items = [.. ticket.Items.OrderBy(item => item.LineNumber)] };
}
