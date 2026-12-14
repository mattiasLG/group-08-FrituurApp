using Aornis;
using FrituurApp.Shared.Domain;
using FrituurApp.Tickets.Application.Contracts.Ports;
using FrituurApp.Tickets.Domain.Tickets;

namespace FrituurApp.Backend.Tests.TestDoubles;

internal sealed class FakeTicketsUnitOfWork : ITicketsUnitOfWork, ITicketRepository
{
    public Ticket? Ticket { get; set; }
    public int Commits { get; private set; }
    public int Saves { get; private set; }
    public bool FailCommit { get; init; }

    public TRepository Repo<TRepository>() where TRepository : class, IRepository => (this as TRepository)!;

    public Task Save<TRepository>(IAggregateRoot aggregate, CancellationToken cancellationToken = default)
        where TRepository : class, IRepository =>
        ((IRepository)Repo<TRepository>()).Save(aggregate, cancellationToken);

    public Task Do(CancellationToken cancellationToken = default)
    {
        if (FailCommit)
            throw new InvalidOperationException("Simulated database failure.");

        Commits++;
        return Task.CompletedTask;
    }

    public Task<Optional<Ticket>> ById(TicketId id, CancellationToken cancellationToken = default) =>
        Task.FromResult(Optional.Of(Ticket?.Id == id ? Ticket : null));

    public Task<Optional<Ticket>> ByOrderId(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(Optional.Of(Ticket?.OrderId == id ? Ticket : null));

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
