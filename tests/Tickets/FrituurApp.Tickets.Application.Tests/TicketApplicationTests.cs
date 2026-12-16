using Aornis;
using FrituurApp.Shared.Domain;
using FrituurApp.Shared.Exceptions;
using FrituurApp.Tickets.Application.Contracts.Data;
using FrituurApp.Tickets.Application.Contracts.Ports;
using FrituurApp.Tickets.Application.Tickets;
using FrituurApp.Tickets.Domain.Tickets;
using FrituurApp.Tickets.Domain.Tickets.Events;
using FrituurApp.Tickets.Shared.IntegrationEvents;
using Moq;

namespace FrituurApp.Tickets.Application.Tests;

public sealed class TicketApplicationTests
{
    private static readonly DateTime Now = new(2026, 12, 10, 12, 0, 0, DateTimeKind.Utc);
    private static readonly Guid TicketGuid = Guid.NewGuid();
    private static TicketItem Item(int line = 1) => TicketItem.Create(line, Guid.NewGuid(), "Frieten", "Fries", 2, "Large", ["Mayo"], ["Onion"], "Hot");
    private static Ticket NewTicket() => Ticket.Create(Guid.NewGuid(), Guid.NewGuid(), 21, [Item()], Now, new TicketId(TicketGuid));
    private static Mock<ITicketsUnitOfWork> UnitOfWork(Mock<ITicketRepository> repo)
    {
        var uow = new Mock<ITicketsUnitOfWork>();
        uow.Setup(x => x.Repo<ITicketRepository>()).Returns(repo.Object);
        uow.Setup(x => x.Do()).Returns(Task.CompletedTask);
        uow.Setup(x => x.Save<ITicketRepository>(It.IsAny<IAggregateRoot>())).Returns(Task.CompletedTask);
        return uow;
    }
    private static Mock<ITicketRepository> Repository() => new();
    private static TimeProvider Clock() => new FrozenTimeProvider(Now);

    [Fact] public async Task CreateTicket_CreatesAndPersistsTicket()
    {
        var repo = Repository(); repo.Setup(x => x.ByOrderId(It.IsAny<Guid>())).ReturnsAsync(Optional<Ticket>.Empty);
        var uow = UnitOfWork(repo); var sut = new CreateTicketFromPayment(uow.Object, Clock());
        var order = Guid.NewGuid(); var payment = Guid.NewGuid();
        var result = await sut.Execute(new(order, payment, 55, [new(1, Guid.NewGuid(), "Frieten", "Fries", 2, "Large", ["Mayo"], ["Ui"], "Warm")]));
        Assert.Equal(order, result.OrderId); Assert.Equal(55, result.OrderNumber); Assert.Equal("Waiting", result.Status); Assert.Equal(0, result.Version);
        Assert.Equal(Now, result.CreatedAtUtc); Assert.Single(result.Items); Assert.Equal("Fries", result.Items[0].Name.En);
        uow.Verify(x => x.Save<ITicketRepository>(It.IsAny<IAggregateRoot>()), Times.Once); uow.Verify(x => x.Do(), Times.Once);
    }
    [Fact] public async Task CreateTicket_WhenSameOrderAndPaymentExists_ReturnsExistingWithoutSaving()
    {
        var existing = NewTicket(); var repo = Repository(); repo.Setup(x => x.ByOrderId(existing.OrderId)).ReturnsAsync(Optional.Of(existing)); var uow = UnitOfWork(repo);
        var result = await new CreateTicketFromPayment(uow.Object, Clock()).Execute(new(existing.OrderId, existing.PaymentId, 99, []));
        Assert.Equal(existing.Id.Value, result.Id); uow.Verify(x => x.Save<ITicketRepository>(It.IsAny<IAggregateRoot>()), Times.Never); uow.Verify(x => x.Do(), Times.Never);
    }
    [Fact] public async Task CreateTicket_WhenOrderHasDifferentPayment_ThrowsConflict()
    {
        var existing = NewTicket(); var repo = Repository(); repo.Setup(x => x.ByOrderId(existing.OrderId)).ReturnsAsync(Optional.Of(existing)); var sut = new CreateTicketFromPayment(UnitOfWork(repo).Object, Clock());
        await Assert.ThrowsAsync<TicketConflictException>(() => sut.Execute(new(existing.OrderId, Guid.NewGuid(), 1, [])));
    }
    [Fact] public async Task CreateTicket_NullInput_Throws()
    {
        var sut = new CreateTicketFromPayment(UnitOfWork(Repository()).Object, Clock());
        await Assert.ThrowsAsync<ArgumentNullException>(() => sut.Execute(null!));
    }

    [Fact] public async Task OpenTicket_ChangesStatusAndSaves()
    {
        var ticket = NewTicket(); var repo = Repository(); repo.Setup(x => x.ById(ticket.Id)).ReturnsAsync(Optional.Of(ticket)); var uow = UnitOfWork(repo);
        var result = await new OpenTicket(uow.Object, Clock()).Execute(new(ticket.Id.Value, 0));
        Assert.Equal("Preparing", result.Status); Assert.Equal(1, result.Version); Assert.Equal(Now, result.StartedAtUtc);
        uow.Verify(x => x.Save<ITicketRepository>(ticket), Times.Once); uow.Verify(x => x.Do(), Times.Once);
    }
    [Fact] public async Task OpenTicket_WhenAlreadyPreparing_IsIdempotent()
    {
        var ticket = NewTicket(); ticket.Open(Now.AddMinutes(-1)); var repo = Repository(); repo.Setup(x => x.ById(ticket.Id)).ReturnsAsync(Optional.Of(ticket)); var uow = UnitOfWork(repo);
        var result = await new OpenTicket(uow.Object, Clock()).Execute(new(ticket.Id.Value, -100));
        Assert.Equal("Preparing", result.Status); uow.Verify(x => x.Save<ITicketRepository>(It.IsAny<IAggregateRoot>()), Times.Never); uow.Verify(x => x.Do(), Times.Never);
    }
    [Fact] public async Task OpenTicket_RejectsStaleVersion()
    {
        var ticket = NewTicket(); var repo = Repository(); repo.Setup(x => x.ById(ticket.Id)).ReturnsAsync(Optional.Of(ticket));
        await Assert.ThrowsAsync<TicketConflictException>(() => new OpenTicket(UnitOfWork(repo).Object, Clock()).Execute(new(ticket.Id.Value, 4)));
    }
    [Fact] public async Task OpenTicket_MissingTicket_ThrowsNotFound()
    {
        var repo = Repository(); repo.Setup(x => x.ById(It.IsAny<TicketId>())).ReturnsAsync(Optional<Ticket>.Empty);
        await Assert.ThrowsAsync<NotFoundException>(() => new OpenTicket(UnitOfWork(repo).Object, Clock()).Execute(new(Guid.NewGuid(), 0)));
    }
    [Fact] public async Task OpenTicket_WhenDone_TranslatesDomainExceptionToConflict()
    {
        var ticket = NewTicket(); ticket.Open(Now.AddMinutes(-2)); ticket.Close(Now.AddMinutes(-1)); var repo = Repository(); repo.Setup(x => x.ById(ticket.Id)).ReturnsAsync(Optional.Of(ticket));
        await Assert.ThrowsAsync<TicketConflictException>(() => new OpenTicket(UnitOfWork(repo).Object, Clock()).Execute(new(ticket.Id.Value, ticket.Version)));
    }

    [Fact] public async Task CloseTicket_ChangesPreparingToDoneAndSaves()
    {
        var ticket = NewTicket(); ticket.Open(Now.AddMinutes(-1)); var repo = Repository(); repo.Setup(x => x.ById(ticket.Id)).ReturnsAsync(Optional.Of(ticket)); var uow = UnitOfWork(repo);
        var result = await new CloseTicket(uow.Object, Clock()).Execute(new(ticket.Id.Value, 1));
        Assert.Equal("Done", result.Status); Assert.Equal(2, result.Version); Assert.Equal(Now, result.CompletedAtUtc); uow.Verify(x => x.Do(), Times.Once);
    }
    [Fact] public async Task CloseTicket_WhenAlreadyDone_IsIdempotent()
    {
        var ticket = NewTicket(); ticket.Open(Now.AddMinutes(-2)); ticket.Close(Now.AddMinutes(-1)); var repo = Repository(); repo.Setup(x => x.ById(ticket.Id)).ReturnsAsync(Optional.Of(ticket)); var uow = UnitOfWork(repo);
        var result = await new CloseTicket(uow.Object, Clock()).Execute(new(ticket.Id.Value, -1)); Assert.Equal("Done", result.Status); uow.Verify(x => x.Do(), Times.Never);
    }
    [Fact] public async Task CloseTicket_RejectsStaleVersion()
    {
        var ticket = NewTicket(); ticket.Open(Now.AddMinutes(-1)); var repo = Repository(); repo.Setup(x => x.ById(ticket.Id)).ReturnsAsync(Optional.Of(ticket));
        await Assert.ThrowsAsync<TicketConflictException>(() => new CloseTicket(UnitOfWork(repo).Object, Clock()).Execute(new(ticket.Id.Value, 0)));
    }
    [Fact] public async Task CloseTicket_RejectsWaitingTicketAsConflict()
    {
        var ticket = NewTicket(); var repo = Repository(); repo.Setup(x => x.ById(ticket.Id)).ReturnsAsync(Optional.Of(ticket));
        await Assert.ThrowsAsync<TicketConflictException>(() => new CloseTicket(UnitOfWork(repo).Object, Clock()).Execute(new(ticket.Id.Value, 0)));
    }

    [Fact] public async Task GetActiveTickets_ReturnsQueryResult()
    {
        var expected = new List<TicketData> { new(Guid.NewGuid(), Guid.NewGuid(), 1, "Waiting", 0, Now, null, null, []) };
        var query = new Mock<IGetActiveTickets>(); query.Setup(x => x.Fetch()).ReturnsAsync(expected);
        var actual = await new GetActiveTickets(query.Object).Execute(new()); Assert.Same(expected, actual); query.Verify(x => x.Fetch(), Times.Once);
    }
    [Fact] public async Task GetTicketById_ReturnsTicketWhenFound()
    {
        var expected = new TicketData(Guid.NewGuid(), Guid.NewGuid(), 1, "Waiting", 0, Now, null, null, []); var query = new Mock<IGetTicketById>(); query.Setup(x => x.Fetch(expected.Id)).ReturnsAsync(Optional.Of(expected));
        var actual = await new GetTicketById(query.Object).Execute(new(expected.Id)); Assert.Equal(expected, actual);
    }
    [Fact] public async Task GetTicketById_ThrowsNotFoundWhenMissing()
    {
        var query = new Mock<IGetTicketById>(); query.Setup(x => x.Fetch(It.IsAny<Guid>())).ReturnsAsync(Optional<TicketData>.Empty);
        await Assert.ThrowsAsync<NotFoundException>(() => new GetTicketById(query.Object).Execute(new(Guid.NewGuid())));
    }
    [Fact] public void Mapper_MapsTicketAndLocalizedItems()
    {
        var ticket = NewTicket(); var data = ticket.ToData(); Assert.Equal(ticket.Id.Value, data.Id); Assert.Equal(ticket.Status.ToString(), data.Status);
        Assert.Equal("Frieten", data.Items[0].Name.Nl); Assert.Equal("Fries", data.Items[0].Name.En); Assert.Equal(new[] {"Mayo"}, data.Items[0].Extras);
    }
    [Fact] public async Task StatusPolicy_PublishesIntegrationEvent()
    {
        var publisher = new Mock<ITicketStatusPublisher>(); publisher.Setup(x => x.Publish(It.IsAny<TicketStatusChangedIntegrationEvent>())).Returns(Task.CompletedTask);
        var ticket = NewTicket(); ticket.Open(Now); var domainEvent = Assert.Single(ticket.DomainEvents.OfType<TicketStatusChanged>());
        await new WhenTicketStatusChangedPublishIntegrationEvent(publisher.Object).Execute(domainEvent);
        publisher.Verify(x => x.Publish(It.Is<TicketStatusChangedIntegrationEvent>(e => e.TicketId == ticket.Id.Value && e.OrderId == ticket.OrderId && e.Status == "Preparing" && e.Version == 1)), Times.Once);
    }

    private sealed class FrozenTimeProvider(DateTime utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(utcNow);
    }
}
