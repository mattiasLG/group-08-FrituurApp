using FrituurApp.Shared.Application.Contracts.Ports;

using FrituurApp.Tickets.Application.DTOs;
using FrituurApp.Tickets.Application.Ports;
using FrituurApp.Tickets.Application.Exceptions;
namespace FrituurApp.Tickets.Application.UseCases.GetActiveTickets;

public sealed class GetActiveTicketsUseCase(IActiveTicketsQuery query) : IUseCase<GetActiveTicketsQuery, IReadOnlyList<TicketDto>>
{
    public Task<IReadOnlyList<TicketDto>> Execute(GetActiveTicketsQuery input, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);
        return query.Fetch(cancellationToken);
    }
}
