using FrituurApp.Backend.Tests.TestDoubles;
using FrituurApp.Shared.Exceptions;
using FrituurApp.Tickets.Application.Contracts.Data;
using FrituurApp.Tickets.Application.Tickets;
using FrituurApp.Tickets.Domain.Tickets;
using Microsoft.Extensions.Logging.Abstractions;

namespace FrituurApp.Backend.Tests;

public sealed class TicketUseCaseTests
{
    [Fact]
    public async Task StartingAndFinishingSaveThroughUnitOfWorkAndRetriesDoNotCommitAgain()
    {
        FakeTicketsUnitOfWork uow = new() { Ticket = TestTickets.Create(DateTime.UtcNow) };
        OpenTicket open = new(uow, TimeProvider.System);
        CloseTicket close = new(uow, TimeProvider.System);
        Ticket ticket = uow.Ticket;

        await open.Execute(new OpenTicketInput(ticket.Id.Value, 0));
        await open.Execute(new OpenTicketInput(ticket.Id.Value, 0));
        await close.Execute(new CloseTicketInput(ticket.Id.Value, 1));
        await close.Execute(new CloseTicketInput(ticket.Id.Value, 1));

        Assert.Equal(2, uow.Commits);
        Assert.Equal(2, uow.Saves);
        Assert.Equal(TicketStatus.Done, ticket.Status);
    }

    [Fact]
    public async Task FailedCommitKeepsEventsForThePersistenceAdapter()
    {
        FakeTicketsUnitOfWork uow = new() { Ticket = TestTickets.Create(DateTime.UtcNow), FailCommit = true };
        OpenTicket useCase = new(uow, TimeProvider.System);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            useCase.Execute(new OpenTicketInput(uow.Ticket.Id.Value, 0)));

        Assert.Equal(0, uow.Commits);
        Assert.NotEmpty(uow.Ticket.DomainEvents);
    }

    [Fact]
    public async Task StaleVersionDoesNotSaveOrCommit()
    {
        FakeTicketsUnitOfWork uow = new() { Ticket = TestTickets.Create(DateTime.UtcNow) };
        OpenTicket useCase = new(uow, TimeProvider.System);

        await Assert.ThrowsAsync<ConflictException>(() =>
            useCase.Execute(new OpenTicketInput(uow.Ticket.Id.Value, 10)));

        Assert.Equal(TicketStatus.Waiting, uow.Ticket.Status);
        Assert.Equal(0, uow.Commits);
        Assert.Equal(0, uow.Saves);
    }

    [Fact]
    public async Task UnknownTicketThrowsNotFound()
    {
        OpenTicket useCase = new(new FakeTicketsUnitOfWork(), TimeProvider.System);

        await Assert.ThrowsAsync<NotFoundException>(() => useCase.Execute(new OpenTicketInput(Guid.NewGuid(), 0)));
    }

    [Fact]
    public async Task RepeatedPaymentCreatesAndCommitsOnlyOneTicket()
    {
        FakeTicketsUnitOfWork uow = new();
        CreateTicketFromPayment useCase = new(uow, TimeProvider.System, NullLogger<CreateTicketFromPayment>.Instance);
        CreateTicketFromPaymentInput input = new(Guid.NewGuid(), Guid.NewGuid(), 123,
            [new CreateTicketItemInput(1, Guid.NewGuid(), "Frieten", "Fries", 1, "large", [], [], null)]);

        TicketData first = await useCase.Execute(input);
        TicketData retry = await useCase.Execute(input);

        Assert.Equal(first.Id, retry.Id);
        Assert.Equal(1, uow.Commits);
        Assert.Equal(1, uow.Saves);
    }
}
