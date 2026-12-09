using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Orders.Domain.Orders;
using FrituurApp.Payments.Domain.Payments;
using FrituurApp.Tickets.Domain.Tickets;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace FrituurApp.Backend.Tests.TestDoubles;

/// <summary>Pretends to commit (no database needed) and counts what would have been inserted.</summary>
internal sealed class CountingCommitSpy : SaveChangesInterceptor
{
    public int Commits { get; private set; }
    public int ItemCount { get; private set; }
    public int OrderCount { get; private set; }
    public int PaymentCount { get; private set; }
    public int TicketCount { get; private set; }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        DbContext context = eventData.Context!;

        Commits++;
        ItemCount = Added<Item>(context);
        OrderCount = Added<Order>(context);
        PaymentCount = Added<Payment>(context);
        TicketCount = Added<Ticket>(context);

        return ValueTask.FromResult(InterceptionResult<int>.SuppressWithResult(1));
    }

    private static int Added<TEntity>(DbContext context) where TEntity : class =>
        context.ChangeTracker.Entries<TEntity>().Count(entry => entry.State == EntityState.Added);
}
