using FrituurApp.Inventory.Application.Contracts.Ports;

namespace FrituurApp.Tickets.Application.Contracts.Ports;

/// <summary>
/// The unit of work of the kitchen. It is a separate port so it does not clash with the
/// <see cref="IUnitOfWork"/> that the Inventory module registers in the same host.
/// </summary>
public interface ITicketsUnitOfWork : IUnitOfWork
{
}
