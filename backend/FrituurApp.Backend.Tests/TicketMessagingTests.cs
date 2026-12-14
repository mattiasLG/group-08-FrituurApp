using FrituurApp.Backend.Tests.TestDoubles;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Tickets.Application.Tickets;
using FrituurApp.Tickets.Domain.Tickets;
using FrituurApp.Tickets.Domain.Tickets.Events;
using FrituurApp.Tickets.Infrastructure.Messaging.IntegrationEvents.Payments.ACLs;
using FrituurApp.Tickets.Shared.IntegrationEvents;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Wolverine.Tracking;

namespace FrituurApp.Backend.Tests;

public sealed class TicketMessagingTests
{
    [Fact]
    public void OrderPaidAclMapsEveryFieldOfTheMessage()
    {
        OrderPaidIntegrationEvent message = TestOrderPaidMessages.Create();

        CreateTicketFromPaymentInput input = OrderPaidAcl.ToInput(message);

        Assert.Equal(message.OrderId, input.OrderId);
        Assert.Equal(message.PaymentId, input.PaymentId);
        Assert.Equal(message.OrderNumber, input.OrderNumber);
        Assert.Equal(2, input.Items.Count);
        Assert.Equal("Fries", input.Items[0].NameEn);
        Assert.Equal(["Mayonaise"], input.Items[0].Extras);
        Assert.Null(input.Items[1].NameEn);
        Assert.Equal(["Uitjes"], input.Items[1].Without);
        Assert.Equal("Goed gebakken", input.Items[1].Note);
    }

    [Fact]
    public async Task OrderPaidMessageOnTheBusCreatesATicket()
    {
        RecordingCreateTicketUseCase createTicket = new();
        using IHost host = await TicketsMessagingHost.Start(createTicket);
        OrderPaidIntegrationEvent message = TestOrderPaidMessages.Create();

        ITrackedSession session = await host.InvokeMessageAndWaitAsync(message);

        CreateTicketFromPaymentInput input = Assert.Single(createTicket.Inputs);
        Assert.Equal(message.OrderId, input.OrderId);
        Assert.Equal(message.PaymentId, input.PaymentId);
        Assert.Single(session.Executed.MessagesOf<OrderPaidIntegrationEvent>());

        await host.StopAsync();
    }

    [Fact]
    public async Task TicketStatusChangeIsPublishedOnTheBus()
    {
        using IHost host = await TicketsMessagingHost.Start(new RecordingCreateTicketUseCase());
        Ticket ticket = TestTickets.Create(DateTime.UtcNow);
        ticket.Open(DateTime.UtcNow);
        TicketStatusChanged domainEvent = ticket.DomainEvents.OfType<TicketStatusChanged>().Single();

        ITrackedSession session = await host.ExecuteAndWaitAsync(async () =>
        {
            await using AsyncServiceScope scope = host.Services.CreateAsyncScope();
            IPolicy<TicketStatusChanged> policy = scope.ServiceProvider.GetRequiredService<IPolicy<TicketStatusChanged>>();
            await policy.Execute(domainEvent);
        });

        TicketStatusChangedIntegrationEvent published =
            session.Sent.SingleMessage<TicketStatusChangedIntegrationEvent>();
        Assert.Equal(domainEvent.EventId, published.EventId);
        Assert.Equal(ticket.Id.Value, published.TicketId);
        Assert.Equal(ticket.OrderId, published.OrderId);
        Assert.Equal(nameof(TicketStatus.Preparing), published.Status);
        Assert.Equal(1, published.Version);

        await host.StopAsync();
    }
}
