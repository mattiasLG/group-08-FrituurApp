using Aornis;
using FrituurApp.Shared.Domain;
using Microsoft.EntityFrameworkCore;
namespace FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Repositories;

public abstract class EfCoreGenericRepository<TAggregate, TId, TContext>(TContext context)
    : IRepository<TAggregate, TId>
    where TAggregate : AggregateRoot<TId>
    where TId : struct, IEntityId
    where TContext : DbContext
{
    protected readonly TContext Context = context;
    public Task<bool> Exists(TId id, CancellationToken cancellationToken = default) =>
        Context.Set<TAggregate>().AnyAsync(aggregate => aggregate.Id.Equals(id), cancellationToken);

    public async Task<Optional<TAggregate>> ById(TId id, CancellationToken cancellationToken = default) =>
        Optional.Of(await Context.Set<TAggregate>().FindAsync([id], cancellationToken));

    public async Task Save(TAggregate aggregate, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(aggregate);
        if (Context.Entry(aggregate).State == EntityState.Detached)
            await Context.Set<TAggregate>().AddAsync(aggregate, cancellationToken);
    }
    public Task Remove(TAggregate aggregate, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Context.Set<TAggregate>().Remove(aggregate);
        return Task.CompletedTask;
    }
}
