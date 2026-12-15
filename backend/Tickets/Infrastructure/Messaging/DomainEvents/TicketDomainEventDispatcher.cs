using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Domain.DomainEvents;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Tickets.Infrastructure.Messaging.DomainEvents;

/// <summary>Runs every registered <see cref="IPolicy{TDomainEvent}"/> for each saved domain event.</summary>
public sealed class TicketDomainEventDispatcher(IServiceProvider serviceProvider)
{
    public async Task Dispatch(IEnumerable<IDomainEvent> domainEvents)
    {
        foreach (IDomainEvent domainEvent in domainEvents)
        {
            Type policyType = typeof(IPolicy<>).MakeGenericType(domainEvent.GetType());

            foreach (object? policy in serviceProvider.GetServices(policyType))
            {
                if (policy is null)
                    continue;

                Task execution = (Task)policyType.GetMethod(nameof(IPolicy<IDomainEvent>.Execute))!
                    .Invoke(policy, [domainEvent])!;

                await execution;
            }
        }
    }
}
