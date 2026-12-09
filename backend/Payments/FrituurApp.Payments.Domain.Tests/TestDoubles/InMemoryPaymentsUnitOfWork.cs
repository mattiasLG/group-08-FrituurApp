using Aornis;
using FrituurApp.Payments.Application.Contracts.Ports;
using FrituurApp.Payments.Domain.Payments;
using FrituurApp.Shared.Domain;

namespace FrituurApp.Payments.Domain.Tests.TestDoubles;

internal sealed class InMemoryPaymentsUnitOfWork : IPaymentsUnitOfWork, IPaymentRepository
{
    public Dictionary<PaymentId, Payment> Payments { get; } = [];
    public int Commits { get; private set; }

    public TRepository Repo<TRepository>() where TRepository : class, IRepository =>
        this as TRepository ?? throw new InvalidOperationException($"No fake for {typeof(TRepository).Name}.");

    public Task Save<TRepository>(IAggregateRoot aggregate, CancellationToken cancellationToken = default)
        where TRepository : class, IRepository =>
        Repo<TRepository>().Save(aggregate, cancellationToken);

    public Task Do(CancellationToken cancellationToken = default)
    {
        Commits++;
        return Task.CompletedTask;
    }

    public Task<bool> Exists(PaymentId id, CancellationToken cancellationToken = default) =>
        Task.FromResult(Payments.ContainsKey(id));

    public Task<Optional<Payment>> ById(PaymentId id, CancellationToken cancellationToken = default) =>
        Task.FromResult(Optional.Of(Payments.GetValueOrDefault(id)));

    public Task Save(Payment aggregate, CancellationToken cancellationToken = default)
    {
        Payments[aggregate.Id] = aggregate;
        return Task.CompletedTask;
    }

    public Task Remove(Payment aggregate, CancellationToken cancellationToken = default)
    {
        Payments.Remove(aggregate.Id);
        return Task.CompletedTask;
    }
}
