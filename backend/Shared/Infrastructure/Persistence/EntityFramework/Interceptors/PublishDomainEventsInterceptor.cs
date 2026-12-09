using FrituurApp.Shared.Domain;
using FrituurApp.Shared.Domain.DomainEvents;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
namespace FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Interceptors;

// Events stay on the aggregate when saving fails. Dispatch is awaited after a successful save.
// This is an in-process flow; durable delivery across process crashes needs an outbox.
public sealed class PublishDomainEventsInterceptor(IDomainEventPublisher publisher) : SaveChangesInterceptor
{
    public override async ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData,
        int result, CancellationToken cancellationToken = default)
    {
        if (eventData.Context is not null) await Publish(eventData.Context);
        return result;
    }
    public override int SavedChanges(SaveChangesCompletedEventData eventData, int result)
    {
        if (eventData.Context is not null) Publish(eventData.Context).GetAwaiter().GetResult();
        return result;
    }
    private async Task Publish(DbContext context)
    {
        IAggregateRoot[] aggregates = context.ChangeTracker.Entries<IAggregateRoot>()
            .Select(entry => entry.Entity).Where(aggregate => aggregate.DomainEvents.Count != 0).ToArray();
        foreach (IAggregateRoot aggregate in aggregates)
        {
            foreach (IDomainEvent domainEvent in aggregate.DomainEvents.ToArray())
                await publisher.Publish(domainEvent);
            aggregate.ClearDomainEvents();
        }
    }
}
