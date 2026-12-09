using FrituurApp.Tickets.Application.Exceptions;
using FrituurApp.Tickets.Application.Ports;
using FrituurApp.Tickets.Application.UseCases.CloseTicket;
using FrituurApp.Tickets.Application.UseCases.CreateTicketFromPayment;
using FrituurApp.Tickets.Application.UseCases.OpenTicket;
using FrituurApp.Tickets.Domain.Entities;
using FrituurApp.Tickets.Domain.Enums;
using FrituurApp.Tickets.Shared.IntegrationEvents;

namespace FrituurApp.Backend.Tests;

public sealed class TicketUseCaseTests
{
    [Fact]
    public async Task StartingAndFinishingCommitBeforePublishingAndRetriesDoNotPublishAgain()
    {
        var uow = new FakeUnitOfWork { Ticket = DomainEventTests.CreateTicket(DateTime.UtcNow) };
        var publisher = new RecordingPublisher(uow);
        var open = new OpenTicketUseCase(uow, publisher, TimeProvider.System);
        var close = new CloseTicketUseCase(uow, publisher, TimeProvider.System);
        var ticket = uow.Ticket;

        await open.HandleAsync(new OpenTicketCommand(ticket.Id, 0));
        await open.HandleAsync(new OpenTicketCommand(ticket.Id, 0));
        await close.HandleAsync(new CloseTicketCommand(ticket.Id, 1));
        await close.HandleAsync(new CloseTicketCommand(ticket.Id, 1));

        Assert.Equal(2, uow.Commits);
        Assert.Equal(new[] { "Preparing", "Done" }, publisher.Events.Select(message => message.Status));
        Assert.Equal(new[] { 1, 2 }, publisher.Events.Select(message => message.Version));
        Assert.Empty(ticket.DomainEvents);
    }

    [Fact]
    public async Task FailedCommitDoesNotPublishStatus()
    {
        var uow = new FakeUnitOfWork
        {
            Ticket = DomainEventTests.CreateTicket(DateTime.UtcNow),
            FailCommit = true
        };
        var publisher = new RecordingPublisher(uow);
        var useCase = new OpenTicketUseCase(uow, publisher, TimeProvider.System);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            useCase.HandleAsync(new OpenTicketCommand(uow.Ticket.Id, 0)));
        Assert.Empty(publisher.Events);
    }

    [Fact]
    public async Task StaleVersionDoesNotCommitOrPublish()
    {
        var uow = new FakeUnitOfWork { Ticket = DomainEventTests.CreateTicket(DateTime.UtcNow) };
        var publisher = new RecordingPublisher(uow);
        var useCase = new OpenTicketUseCase(uow, publisher, TimeProvider.System);

        await Assert.ThrowsAsync<TicketConflictException>(() =>
            useCase.HandleAsync(new OpenTicketCommand(uow.Ticket.Id, 10)));
        Assert.Equal(TicketStatus.Waiting, uow.Ticket.Status);
        Assert.Equal(0, uow.Commits);
        Assert.Empty(publisher.Events);
    }

    [Fact]
    public async Task RepeatedPaymentCreatesAndCommitsOnlyOneTicket()
    {
        var uow = new FakeUnitOfWork();
        var useCase = new CreateTicketFromPaymentUseCase(uow, TimeProvider.System);
        var command = new CreateTicketFromPaymentCommand(Guid.NewGuid(), Guid.NewGuid(), 123,
            [new CreateTicketItem(1, Guid.NewGuid(), "Frieten", "Fries", 1, "large", [], [], null)]);

        var first = await useCase.HandleAsync(command);
        var retry = await useCase.HandleAsync(command);

        Assert.Equal(first.Id, retry.Id);
        Assert.Equal(1, uow.Commits);
    }

    private sealed class FakeUnitOfWork : ITicketsUnitOfWork
    {
        public Ticket? Ticket { get; set; }
        public int Commits { get; private set; }
        public bool FailCommit { get; init; }
        public Task<Ticket?> GetTicketAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(Ticket?.Id == id ? Ticket : null);
        public Task<Ticket?> GetTicketByOrderAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(Ticket?.OrderId == id ? Ticket : null);
        public Task<IReadOnlyList<Ticket>> GetTicketsAsync(
            IReadOnlyCollection<TicketStatus> statuses, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<Ticket>>(Ticket is not null && statuses.Contains(Ticket.Status) ? [Ticket] : []);
        public Task AddTicketAsync(Ticket ticket, CancellationToken cancellationToken = default)
        {
            Ticket = ticket;
            return Task.CompletedTask;
        }
        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            if (FailCommit) throw new InvalidOperationException("Simulated database failure.");
            Commits++;
            return Task.CompletedTask;
        }
    }

    private sealed class RecordingPublisher(FakeUnitOfWork uow) : ITicketStatusPublisher
    {
        public List<TicketStatusChangedIntegrationEvent> Events { get; } = [];
        public Task PublishAsync(TicketStatusChangedIntegrationEvent message, CancellationToken cancellationToken = default)
        {
            Assert.True(uow.Commits > Events.Count, "The ticket must be committed before publishing its status.");
            Events.Add(message);
            return Task.CompletedTask;
        }
    }
}
