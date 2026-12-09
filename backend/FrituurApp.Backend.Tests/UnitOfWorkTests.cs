using FrituurApp.Backend.Tests.TestDoubles;
using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework;
using FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Configuration.Vendors;
using FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Repositories;
using FrituurApp.Orders.Domain.Orders;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Repositories;
using FrituurApp.Payments.Domain.Payments;
using FrituurApp.Payments.Domain.Payments.ValueObjects;
using FrituurApp.Payments.Infrastructure.Persistence.EntityFramework;
using FrituurApp.Payments.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Payments.Infrastructure.Persistence.EntityFramework.Repositories;
using FrituurApp.Tickets.Domain.Tickets;
using FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework;
using FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Backend.Tests;

public sealed class UnitOfWorkTests
{
    [Fact]
    public async Task InventoryAddsAreStagedAndCommittedTogetherByUnitOfWork()
    {
        CountingCommitSpy spy = new();
        await using TestInventoryDbContext context = new(spy);
        InventoryUnitOfWork uow = new(context, new ItemRepository(context));

        await uow.Save<IItemRepository>(TestItems.Create());
        await uow.Save<IItemRepository>(TestItems.Create());
        Assert.Equal(0, spy.Commits);

        await uow.Do();
        Assert.Equal(1, spy.Commits);
        Assert.Equal(2, spy.ItemCount);
    }

    [Fact]
    public async Task OrderAddsAreStagedAndCommittedTogetherByUnitOfWork()
    {
        CountingCommitSpy spy = new();
        await using OrdersDbContext context = new(Options<OrdersDbContext>(spy));
        OrdersUnitOfWork uow = new(context, new OrderRepository(context));

        await uow.Save<IOrderRepository>(TestOrders.Create());
        await uow.Save<IOrderRepository>(TestOrders.Create());
        Assert.Equal(0, spy.Commits);

        await uow.Do();
        Assert.Equal(1, spy.Commits);
        Assert.Equal(2, spy.OrderCount);
    }

    [Fact]
    public async Task PaymentAddsAreStagedAndCommittedTogetherByUnitOfWork()
    {
        CountingCommitSpy spy = new();
        await using PaymentsDbContext context = new(Options<PaymentsDbContext>(spy));
        PaymentsUnitOfWork uow = new(context, new PaymentRepository(context));

        await uow.Save<IPaymentRepository>(BankTransfer());
        await uow.Save<IPaymentRepository>(BankTransfer());
        Assert.Equal(0, spy.Commits);

        await uow.Do();
        Assert.Equal(1, spy.Commits);
        Assert.Equal(2, spy.PaymentCount);
    }

    [Fact]
    public async Task TicketAddsAreStagedAndCommittedTogetherByUnitOfWork()
    {
        CountingCommitSpy spy = new();
        await using TicketsDbContext context = new(Options<TicketsDbContext>(spy));
        TicketsUnitOfWork uow = new(context, new TicketRepository(context));

        await uow.Save<ITicketRepository>(TestTickets.Create(DateTime.UtcNow));
        await uow.Save<ITicketRepository>(TestTickets.Create(DateTime.UtcNow));
        Assert.Equal(0, spy.Commits);

        await uow.Do();
        Assert.Equal(1, spy.Commits);
        Assert.Equal(2, spy.TicketCount);
    }

    [Fact]
    public void InventoryModelDoesNotRequireAnInventorySchemaMigration()
    {
        using ServiceProvider services = new ServiceCollection().BuildServiceProvider();
        using PostgresDomainDbContext context = new(services, TestConfiguration.Create());
        Assert.False(context.Database.HasPendingModelChanges());
    }

    [Fact]
    public void OrdersModelDoesNotRequireAnOrdersSchemaMigration()
    {
        using OrdersDbContext context = new(Options<OrdersDbContext>());
        Assert.False(context.Database.HasPendingModelChanges());
    }

    [Fact]
    public void PaymentsModelDoesNotRequireAPaymentsSchemaMigration()
    {
        using PaymentsDbContext context = new(Options<PaymentsDbContext>());
        Assert.False(context.Database.HasPendingModelChanges());
    }

    [Fact]
    public void TicketsModelDoesNotRequireATicketsSchemaMigration()
    {
        using TicketsDbContext context = new(Options<TicketsDbContext>());
        Assert.False(context.Database.HasPendingModelChanges());
    }

    private static Payment BankTransfer() =>
        Payment.Create(Guid.NewGuid(), PaymentMethod.BankTransfer, PaymentAmount.Create(7.50m));

    private static DbContextOptions<TContext> Options<TContext>(params Microsoft.EntityFrameworkCore.Diagnostics.IInterceptor[] interceptors)
        where TContext : DbContext =>
        new DbContextOptionsBuilder<TContext>()
            .UseNpgsql(TestConfiguration.ConnectionString)
            .AddInterceptors(interceptors)
            .Options;
}
