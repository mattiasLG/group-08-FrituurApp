using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Tickets.Application.Contracts.Data;
using FrituurApp.Tickets.Application.Tickets;
using FrituurApp.Tickets.Infrastructure.WebApi.Controllers.Tickets;
using Microsoft.AspNetCore.Http.HttpResults;
using Moq;

namespace FrituurApp.Tickets.Api.Tests;

public sealed class TicketsEndpointTests
{
    private static TicketData Sample(Guid? id = null) => new(id ?? Guid.NewGuid(), Guid.NewGuid(), 18, "Waiting", 0, DateTime.UtcNow, null, null, []);

    [Fact] public async Task GetActiveTickets_ReturnsOkWithTickets()
    {
        IReadOnlyList<TicketData> tickets = [Sample(), Sample()]; var useCase = new Mock<IUseCase<GetActiveTicketsInput, IReadOnlyList<TicketData>>>(); useCase.Setup(x => x.Execute(It.IsAny<GetActiveTicketsInput>())).ReturnsAsync(tickets);
        var result = await GetActiveTicketsController.Invoke(new(useCase.Object));
        var ok = Assert.IsType<Ok<IReadOnlyList<TicketData>>>(result); Assert.Equal(2, ok.Value!.Count);
    }
    [Fact] public async Task GetTicketById_ReturnsOkWithTicket()
    {
        var ticket = Sample(); var useCase = new Mock<IUseCase<GetTicketByIdInput, TicketData>>(); useCase.Setup(x => x.Execute(It.Is<GetTicketByIdInput>(i => i.TicketId == ticket.Id))).ReturnsAsync(ticket);
        var result = await GetTicketByIdController.Invoke(new(ticket.Id, useCase.Object));
        Assert.Equal(ticket, Assert.IsType<Ok<TicketData>>(result).Value);
    }
    [Fact] public async Task OpenTicket_PassesRouteIdAndExpectedVersion()
    {
        var ticket = Sample(); var useCase = new Mock<IUseCase<OpenTicketInput, TicketData>>(); useCase.Setup(x => x.Execute(It.IsAny<OpenTicketInput>())).ReturnsAsync(ticket);
        var result = await OpenTicketController.Invoke(new(ticket.Id, new ChangeTicketStatusBody(7), useCase.Object));
        Assert.IsType<Ok<TicketData>>(result); useCase.Verify(x => x.Execute(It.Is<OpenTicketInput>(i => i.TicketId == ticket.Id && i.ExpectedVersion == 7)), Times.Once);
    }
    [Fact] public async Task CloseTicket_PassesRouteIdAndExpectedVersion()
    {
        var ticket = Sample(); var useCase = new Mock<IUseCase<CloseTicketInput, TicketData>>(); useCase.Setup(x => x.Execute(It.IsAny<CloseTicketInput>())).ReturnsAsync(ticket);
        var result = await CloseTicketController.Invoke(new(ticket.Id, new ChangeTicketStatusBody(4), useCase.Object));
        Assert.IsType<Ok<TicketData>>(result); useCase.Verify(x => x.Execute(It.Is<CloseTicketInput>(i => i.TicketId == ticket.Id && i.ExpectedVersion == 4)), Times.Once);
    }
    [Fact] public async Task SimulateTicket_InvokesCreateUseCase()
    {
        var ticket = Sample(); var useCase = new Mock<IUseCase<CreateTicketFromPaymentInput, TicketData>>(); useCase.Setup(x => x.Execute(It.IsAny<CreateTicketFromPaymentInput>())).ReturnsAsync(ticket);
        var result = await SimulateTicketController.Invoke(new(useCase.Object));
        Assert.Equal(ticket, Assert.IsType<Ok<TicketData>>(result).Value);
        useCase.Verify(x => x.Execute(It.Is<CreateTicketFromPaymentInput>(i => i.Items.Count == 3 && i.OrderNumber > 0)), Times.Once);
    }
}
