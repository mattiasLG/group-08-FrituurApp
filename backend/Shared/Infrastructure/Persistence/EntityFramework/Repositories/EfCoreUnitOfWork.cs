using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Domain;
using Microsoft.EntityFrameworkCore;
namespace FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Repositories;

public abstract class EfCoreUnitOfWork<TContext>(TContext context) : IUnitOfWork
    where TContext : DbContext
{
    protected TContext Context { get; } = context;
    private readonly Dictionary<Type, IRepository> _repositories = [];

    protected void Register<TRepository>(TRepository repository) where TRepository : class, IRepository =>
        _repositories.Add(typeof(TRepository), repository);

    public TRepository Repo<TRepository>() where TRepository : class, IRepository =>
        _repositories.TryGetValue(typeof(TRepository), out IRepository? repository)
            ? (TRepository)repository
            : throw new InvalidOperationException($"Repository {typeof(TRepository).Name} is not registered in this context.");

    public Task Save<TRepository>(IAggregateRoot aggregate, CancellationToken cancellationToken = default)
        where TRepository : class, IRepository => Repo<TRepository>().Save(aggregate, cancellationToken);

    public virtual async Task Do(CancellationToken cancellationToken = default) =>
        await Context.SaveChangesAsync(cancellationToken);
}
