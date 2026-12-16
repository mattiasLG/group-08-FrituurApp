using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using FrituurApp.Shared.Domain.DomainEvents;
using FrituurApp.Shared.Logging;
using FrituurApp.Shared.Application.Contracts.Ports;

namespace FrituurApp.Shared.Infrastructure.Messaging.DomainEvents;

public abstract class GenericPolicyDomainEventListenerWithDI(
    IServiceProvider serviceProvider,
    ILogger<GenericPolicyDomainEventListenerWithDI> logger
) : IDomainEventListener
{
    private readonly IReadOnlyDictionary<Type, List<Type>> _policiesByDomainEventType
        = GetPoliciesByDomainEventType();

    public Task Listen(IDomainEvent domainEvent)
    {
        string eventName = domainEvent.GetType().FullName ?? "UnknownDomainEvent";
        logger.LogListeningForDomainEvent(eventName);

        List<Type> policyTypes = [.._policiesByDomainEventType.GetValueOrDefault(
            domainEvent.GetType(),
            []
        )];

        return InvokePolicies(policyTypes, domainEvent);
    }

    private Task InvokePolicies(
        IEnumerable<Type> policyTypes,
        IDomainEvent domainEvent
    )
    {
        foreach (Type policyType in policyTypes)
        {
            _ = Task.Run(async () =>
            {
                try
                {
                    object? policy = serviceProvider.CreateScope()
                        .ServiceProvider.GetService(policyType);

                    if (policy == null)
                    {
                        logger.LogNoServiceFoundForPolicy(policyType.FullName);

                        return;
                    }

                    string eventTypeName = domainEvent.GetType().FullName ?? "UnknownDomainEvent";
                    logger.LogInvokingPolicy(policyType.FullName, eventTypeName);

                    await ((dynamic)policy).Execute((dynamic)domainEvent);
                }
                catch (Exception ex)
                {
                    logger.LogErrorInvokingPolicy(ex, policyType.FullName, ex.Message);
                }
            });
        }

        return Task.CompletedTask;
    }

    private static Dictionary<Type, List<Type>> GetPoliciesByDomainEventType()
    {
        return AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(assembly => assembly.GetTypes())
            .Where(type => !type.IsAbstract && !type.IsInterface)
            .SelectMany(type => type.GetInterfaces(), (type, interfaceType) => new { type, interfaceType })
            .Where(t => t.interfaceType.IsGenericType &&
                        t.interfaceType.GetGenericTypeDefinition() == typeof(IPolicy<>))
            .GroupBy(
                t => t.interfaceType.GetGenericArguments()[0],
                t => t.type
            )
            .ToDictionary(
                g => g.Key,
                g => g.ToList()
            );
    }
}
