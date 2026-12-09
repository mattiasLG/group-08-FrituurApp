using Aornis;
using FrituurApp.Shared.Domain;
using FrituurApp.Tickets.Application.Exceptions;
using FrituurApp.Tickets.Application.Ports;
using FrituurApp.Tickets.Application.UseCases.CloseTicket;
using FrituurApp.Tickets.Application.UseCases.CreateTicketFromPayment;
using FrituurApp.Tickets.Application.UseCases.OpenTicket;
using FrituurApp.Tickets.Domain.Entities;
using FrituurApp.Tickets.Domain.Enums;
using FrituurApp.Tickets.Domain.Repositories;

namespace FrituurApp.Backend.Tests;

public sealed class TicketUseCaseTests
{
    [Fact]
    public async Task StartingAndFinishingSaveThroughUnitOfWorkAndRetriesDoNotCommitAgain()
    {
        var uow = new FakeUnitOfWork { Ticket = DomainEventTests.CreateTicket(DateTime.UtcNow) };
        var open = new OpenTicketUseCase(uow, TimeProvider.System);
        var close = new CloseTicketUseCase(uow, TimeProvider.System);
        var ticket = uow.Ticket;
        await open.Execute(new OpenTicketCommand(ticket.Id.Value, 0));
        await open.Execute(new OpenTicketCommand(ticket.Id.Value, 0));
        await close.Execute(new CloseTicketCommand(ticket.Id.Value, 1));
        await close.Execute(new CloseTicketCommand(ticket.Id.Value, 1));
        Assert.Equal(2, uow.Commits);
        Assert.Equal(2, uow.Saves);
        Assert.Equal(TicketStatus.Done, ticket.Status);
    }

    [Fact]
    public async Task FailedCommitKeepsEventsForThePersistenceAdapter()
    {
        var uow = new FakeUnitOfWork { Ticket = DomainEventTests.CreateTicket(DateTime.UtcNow), FailCommit = true };
        var useCase = new OpenTicketUseCase(uow, TimeProvider.System);
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            useCase.Execute(new OpenTicketCommand(uow.Ticket.Id.Value, 0)));
        Assert.Equal(0, uow.Commits);
        Assert.NotEmpty(uow.Ticket.DomainEvents);
    }

    [Fact]
    public async Task StaleVersionDoesNotSaveOrCommit()
    {
        var uow = new FakeUnitOfWork { Ticket = DomainEventTests.CreateTicket(DateTime.UtcNow) };
        var useCase = new OpenTicketUseCase(uow, TimeProvider.System);
        await Assert.ThrowsAsync<TicketConflictException>(() =>
            useCase.Execute(new OpenTicketCommand(uow.Ticket.Id.Value, 10)));
        Assert.Equal(TicketStatus.Waiting, uow.Ticket.Status);
        Assert.Equal(0, uow.Commits);
        Assert.Equal(0, uow.Saves);
    }

    [Fact]
    public async Task RepeatedPaymentCreatesAndCommitsOnlyOneTicket()
    {
        var uow = new FakeUnitOfWork();
        var useCase = new CreateTicketFromPaymentUseCase(uow, TimeProvider.System);
        var command = new CreateTicketFromPaymentCommand(Guid.NewGuid(), Guid.NewGuid(), 123,
            [new CreateTicketItem(1, Guid.NewGuid(), "Frieten", "Fries", 1, "large", [], [], null)]);
        var first = await useCase.Execute(command);
        var retry = await useCase.Execute(command);
        Assert.Equal(first.Id, retry.Id);
        Assert.Equal(1, uow.Commits);
        Assert.Equal(1, uow.Saves);
    }

    private sealed class FakeUnitOfWork : ITicketsUnitOfWork, ITicketRepository
    {
        public Ticket? Ticket { get; set; }
        public int Commits { get; private set; }
        public int Saves { get; private set; }
        public bool FailCommit { get; init; }
        public TRepository Repo<TRepository>() where TRepository : class, IRepository => (this as TRepository)!;
        public Task Save<TRepository>(IAggregateRoot aggregate, CancellationToken cancellationToken = default)
            where TRepository : class, IRepository => ((IRepository)Repo<TRepository>()).Save(aggregate, cancellationToken);
        public Task Do(CancellationToken cancellationToken = default)
        {
            if (FailCommit) throw new InvalidOperationException("Simulated database failure.");
            Commits++;
            return Task.CompletedTask;
        }
        public Task<Optional<Ticket>> ById(TicketId id, CancellationToken cancellationToken = default) =>
            Task.FromResult(Optional.Of(Ticket?.Id == id ? Ticket : null));
        public Task<Ticket?> ByOrderId(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(Ticket?.OrderId == id ? Ticket : null);
        public Task<bool> Exists(TicketId id, CancellationToken cancellationToken = default) =>
            Task.FromResult(Ticket?.Id == id);
        public Task Save(Ticket ticket, CancellationToken cancellationToken = default)
        {
            Ticket = ticket;
            Saves++;
            return Task.CompletedTask;
        }
        public Task Remove(Ticket ticket, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }
}