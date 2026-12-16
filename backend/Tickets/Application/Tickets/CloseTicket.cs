using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Tickets.Application.Contracts.Data;
using FrituurApp.Tickets.Application.Contracts.Ports;
using FrituurApp.Tickets.Domain.Tickets;

namespace FrituurApp.Tickets.Application.Tickets;

public sealed class CloseTicket(
    ITicketsUnitOfWork uow,
    TimeProvider timeProvider
) : IUseCase<CloseTicketInput, TicketData>
{
    public async Task<TicketData> Execute(CloseTicketInput input)
    {
        Ticket ticket = await TicketGuard.Load(uow, input.TicketId);

        if (ticket.Status == TicketStatus.Done)
            return ticket.ToData();

        TicketGuard.EnsureExpectedVersion(ticket, input.ExpectedVersion);
        TicketGuard.ChangeStatus(() => ticket.Close(timeProvider.GetUtcNow().UtcDateTime));

        await uow.Save<ITicketRepository>(ticket);
        await uow.Do();

        return ticket.ToData();
    }
}
