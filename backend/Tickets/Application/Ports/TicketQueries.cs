using FrituurApp.Tickets.Application.DTOs;
namespace FrituurApp.Tickets.Application.Ports;

public interface IActiveTicketsQuery
{ Task<IReadOnlyList<TicketDto>> Fetch(CancellationToken cancellationToken = default); }
public interface ITicketDetailsQuery
{ Task<TicketDto?> Fetch(Guid id, CancellationToken cancellationToken = default); }
