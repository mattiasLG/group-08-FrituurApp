using FrituurApp.Orders.Domain.Repositories;
using FrituurApp.Tickets.Domain.Repositories;
using FrituurApp.Orders.Domain.Entities;
using FrituurApp.Orders.Domain.ValueObjects;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Repositories;
using FrituurApp.Tickets.Infrastructure.Persistence;
using FrituurApp.Tickets.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework;
using FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Repositories;
using InventoryText = FrituurApp.Inventory.Domain.Items.ValueObjects.LocalizedText;
using InventoryLanguage = FrituurApp.Inventory.Domain.Items.ValueObjects.Language;
using FrituurApp.Inventory.Domain.Items.ValueObjects;
using LocalizedText = FrituurApp.Orders.Domain.ValueObjects.LocalizedText;

namespace FrituurApp.Backend.Tests;

public sealed class UnitOfWorkTests
{
    // Saving is intercepted before any database connection is opened.
    private const string ConnectionString = "Host=localhost;Database=unused;Username=unused;Password=unused";

    [Fact]
    public async Task InventoryAddsAreStagedAndCommittedTogetherByUnitOfWork()
    {
        var spy = new CommitSpy();
        await using var context = new TestInventoryDbContext(spy);
        var uow = new EntityFrameworkUoW(context, new ItemRepository(context));
        var text = InventoryText.Create(new Dictionary<InventoryLanguage, string>
        {
            [InventoryLanguage.Nl] = "Frieten",
            [InventoryLanguage.En] = "Fries"
        });
        Item CreateItem() => Item.Create(text, text, text, Price.Create(3m),
            StockQuantity.Create(10), MinimumStockQuantity.Create(2),
            [FrituurApp.Inventory.Domain.Enums.Allergen.Gluten()], true);

        await uow.Save<IItemRepository>(CreateItem());
        await uow.Save<IItemRepository>(CreateItem());
        Assert.Equal(0, spy.Commits);

        await uow.Do();
        Assert.Equal(1, spy.Commits);
        Assert.Equal(2, spy.ItemCount);
    }

    [Fact]
    public async Task OrderAddsAreStagedAndCommittedTogetherByUnitOfWork()
    {
        var spy = new CommitSpy();
        var options = new DbContextOptionsBuilder<OrdersDbContext>()
            .UseNpgsql(ConnectionString).AddInterceptors(spy).Options;
        await using var context = new OrdersDbContext(options);
        var uow = new OrdersUnitOfWork(context, new EfCoreOrderRepository(context));

        await uow.Save<IOrderRepository>(CreateOrder());
        await uow.Save<IOrderRepository>(CreateOrder());
        Assert.Equal(0, spy.Commits);

        await uow.Do();
        Assert.Equal(1, spy.Commits);
        Assert.Equal(2, spy.OrderCount);
    }

    [Fact]
    public async Task TicketAddsAreStagedAndCommittedTogetherByUnitOfWork()
    {
        var spy = new CommitSpy();
        var options = new DbContextOptionsBuilder<TicketsDbContext>()
            .UseNpgsql(ConnectionString).AddInterceptors(spy).Options;
        await using var context = new TicketsDbContext(options);
        var uow = new TicketsUnitOfWork(context, new TicketRepository(context));

        await uow.Save<ITicketRepository>(DomainEventTests.CreateTicket(DateTime.UtcNow));
        await uow.Save<ITicketRepository>(DomainEventTests.CreateTicket(DateTime.UtcNow));
        Assert.Equal(0, spy.Commits);

        await uow.Do();
        Assert.Equal(1, spy.Commits);
        Assert.Equal(2, spy.TicketCount);
    }

    [Fact]
    public void SharedBaseClassDoesNotRequireATicketsSchemaMigration()
    {
        var options = new DbContextOptionsBuilder<TicketsDbContext>().UseNpgsql(ConnectionString).Options;
        using var context = new TicketsDbContext(options);
        Assert.False(context.Database.HasPendingModelChanges());
    }

    [Fact]
    public void TypedOrderIdentityDoesNotRequireAnOrdersSchemaMigration()
    {
        var options = new DbContextOptionsBuilder<OrdersDbContext>().UseNpgsql(ConnectionString).Options;
        using var context = new OrdersDbContext(options);
        Assert.False(context.Database.HasPendingModelChanges());
    }

    private static Order CreateOrder() => Order.Create(
        [OrderItem.Create(Guid.NewGuid(), LocalizedText.Create("Frieten"),
            LocalizedText.Create("Grote frieten"), LocalizedText.Create("Aardappelen"),
            Money.Create(3m), 10, 1, [], true)],
        CustomerInformation.Create("Test", "test@example.com"), OrderDetails.CreatePickup());

    private sealed class CommitSpy : SaveChangesInterceptor
    {
        public int Commits { get; private set; }
        public int OrderCount { get; private set; }
        public int TicketCount { get; private set; }
        public int ItemCount { get; private set; }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData, InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            Commits++;
            OrderCount = eventData.Context!.ChangeTracker.Entries<Order>()
                .Count(entry => entry.State == EntityState.Added);
            TicketCount = eventData.Context.ChangeTracker.Entries<FrituurApp.Tickets.Domain.Entities.Ticket>()
                .Count(entry => entry.State == EntityState.Added);
            ItemCount = eventData.Context.ChangeTracker.Entries<Item>()
                .Count(entry => entry.State == EntityState.Added);
            return ValueTask.FromResult(InterceptionResult<int>.SuppressWithResult(1));
        }
    }

    private sealed class TestInventoryDbContext(CommitSpy spy) : InventoryDomainDbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) =>
            optionsBuilder.UseNpgsql(ConnectionString).AddInterceptors(spy);
    }
}
