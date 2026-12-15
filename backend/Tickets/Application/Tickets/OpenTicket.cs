using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Tickets.Application.Contracts.Data;
using FrituurApp.Tickets.Application.Contracts.Ports;
using FrituurApp.Tickets.Domain.Tickets;

namespace FrituurApp.Tickets.Application.Tickets;

public sealed class OpenTicket(
    ITicketsUnitOfWork uow,
    TimeProvider timeProvider
) : IUseCase<OpenTicketInput, TicketData>
{
    public async Task<TicketData> Execute(OpenTicketInput input)
    {
        Ticket ticket = await TicketGuard.Load(uow, input.TicketId);

        if (ticket.Status == TicketStatus.Preparing)
            return ticket.ToData();

        TicketGuard.EnsureExpectedVersion(ticket, input.ExpectedVersion);
        TicketGuard.ChangeStatus(() => ticket.Open(timeProvider.GetUtcNow().UtcDateTime));

        await uow.Save<ITicketRepository>(ticket);
        await uow.Do();

        return ticket.ToData();
    }
}
