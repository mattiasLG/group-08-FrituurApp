using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Domain.DomainEvents;
using FrituurApp.Tickets.Application.Tickets;
using FrituurApp.Tickets.Domain.Tickets;
using FrituurApp.Tickets.Domain.Tickets.Events;
using FrituurApp.Tickets.Infrastructure.Messaging.DomainEvents;
using FrituurApp.Tickets.Infrastructure.Messaging.IntegrationEvents;
using FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework.Configuration.Domain;
using FrituurApp.Tickets.Shared.IntegrationEvents;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace FrituurApp.Tickets.Infrastructure.Tests;

public sealed class TicketInfrastructureTests
{
    [Fact] public void OrderPaidMapping_MapsAllOrderAndItemFields()
    {
        var order = Guid.NewGuid(); var payment = Guid.NewGuid(); var product = Guid.NewGuid();
        var message = new OrderPaidIntegrationEvent(Guid.NewGuid(), order, payment, 91,
            [new(2, product, "Frieten", "Fries", 3, "Large", ["Mayo"], ["Ui"], "Warm")], DateTime.UtcNow);
        var input = OrderPaidMapping.ToInput(message); var item = Assert.Single(input.Items);
        Assert.Equal(order, input.OrderId); Assert.Equal(payment, input.PaymentId); Assert.Equal(91, input.OrderNumber);
        Assert.Equal(2, item.LineNumber); Assert.Equal(product, item.ProductId); Assert.Equal("Frieten", item.NameNl); Assert.Equal("Fries", item.NameEn);
        Assert.Equal(3, item.Quantity); Assert.Equal("Large", item.Portion); Assert.Equal(new[] {"Mayo"}, item.Extras); Assert.Equal(new[] {"Ui"}, item.Without); Assert.Equal("Warm", item.Note);
    }
    [Fact] public void OrderPaidMapping_NullMessageThrows() => Assert.Throws<ArgumentNullException>(() => OrderPaidMapping.ToInput(null!));
    [Fact] public void OrderPaidMapping_MapsEmptyItemCollection()
    {
        var message = new OrderPaidIntegrationEvent(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 1, [], DateTime.UtcNow);
        Assert.Empty(OrderPaidMapping.ToInput(message).Items);
    }

    [Fact] public void TicketConfiguration_ConfiguresUniqueOrderIndexAndStatusIndex()
    {
        using var context = new ModelContext(); var entity = context.Model.FindEntityType(typeof(Ticket))!;
        Assert.Contains(entity.GetIndexes(), index => index.IsUnique && index.Properties.Any(p => p.Name == nameof(Ticket.OrderId)));
        Assert.Contains(entity.GetIndexes(), index => index.Properties.Any(p => p.Name == nameof(Ticket.Status)));
    }
    [Fact] public void TicketConfiguration_UsesStatusStringAndVersionConcurrencyToken()
    {
        using var context = new ModelContext(); var entity = context.Model.FindEntityType(typeof(Ticket))!;
        var status = entity.FindProperty(nameof(Ticket.Status))!; var version = entity.FindProperty(nameof(Ticket.Version))!;
        Assert.Equal(typeof(string), status.GetProviderClrType()); Assert.True(version.IsConcurrencyToken);
    }
    [Fact] public void TicketConfiguration_IgnoresDomainEvents()
    {
        using var context = new ModelContext(); var entity = context.Model.FindEntityType(typeof(Ticket))!;
        Assert.Null(entity.FindProperty("DomainEvents"));
    }

    [Fact] public async Task DomainEventDispatcher_ExecutesRegisteredPolicy()
    {
        var policy = new RecordingPolicy(); var services = new ServiceCollection(); services.AddSingleton<IPolicy<TicketStatusChanged>>(policy);
        using var provider = services.BuildServiceProvider(); var ticket = TicketFactory.Create(); ticket.Open(DateTime.UtcNow);
        await new TicketDomainEventDispatcher(provider).Dispatch(ticket.DomainEvents);
        Assert.Single(policy.Events);
    }
    [Fact] public async Task DomainEventDispatcher_DoesNothingWhenNoPolicyRegistered()
    {
        using var provider = new ServiceCollection().BuildServiceProvider(); var ticket = TicketFactory.Create(); ticket.Open(DateTime.UtcNow);
        await new TicketDomainEventDispatcher(provider).Dispatch(ticket.DomainEvents);
    }

    private sealed class ModelContext : FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework.Configuration.TicketsDomainDbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) => optionsBuilder.UseNpgsql("Host=localhost;Database=test;Username=test;Password=test");
    }
    private sealed class RecordingPolicy : IPolicy<TicketStatusChanged>
    {
        public List<TicketStatusChanged> Events { get; } = [];
        public Task Execute(TicketStatusChanged domainEvent) { Events.Add(domainEvent); return Task.CompletedTask; }
    }
    private static class TicketFactory
    {
        public static Ticket Create() => Ticket.Create(Guid.NewGuid(), Guid.NewGuid(), 1, [TicketItem.Create(1, Guid.NewGuid(), "Frieten", null, 1)], DateTime.UtcNow);
    }
}
