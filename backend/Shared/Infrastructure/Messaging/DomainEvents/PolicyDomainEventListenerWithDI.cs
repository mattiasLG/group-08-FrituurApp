using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Domain.DomainEvents;
using Microsoft.Extensions.DependencyInjection;
namespace FrituurApp.Shared.Infrastructure.Messaging.DomainEvents;

public sealed class PolicyDomainEventListenerWithDI(IServiceProvider services) : IDomainEventListener
{
    public async Task Listen(IDomainEvent domainEvent)
    {
        Type policyType = typeof(IPolicy<>).MakeGenericType(domainEvent.GetType());
        foreach (object? policy in services.GetServices(policyType))
        {
            if (policy is not null)
                await ((dynamic)policy).Execute((dynamic)domainEvent);
        }
    }
}
