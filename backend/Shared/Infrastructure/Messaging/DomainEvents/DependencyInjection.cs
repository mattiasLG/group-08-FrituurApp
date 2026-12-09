using System.Reflection;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Domain.DomainEvents;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Interceptors;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FrituurApp.Shared.Infrastructure.Messaging.DomainEvents;

public static class DependencyInjection
{
    /// <summary>
    /// Registers the in-process domain event pipeline. Safe to call from every bounded context.
    /// </summary>
    public static IServiceCollection AddDomainEventServices(this IServiceCollection services)
    {
        services.TryAddScoped<IDomainEventPublisher, DomainEventPublisher>();
        services.TryAddEnumerable(ServiceDescriptor.Scoped<IDomainEventListener, PolicyDomainEventListenerWithDI>());
        services.TryAddScoped<PublishDomainEventsInterceptor>();
        return services;
    }

    /// <summary>
    /// Registers every <see cref="IPolicy{TDomainEvent}"/> implementation found in
    /// <paramref name="applicationAssembly"/>, by interface and by concrete type.
    /// </summary>
    public static IServiceCollection AddPolicies(this IServiceCollection services, Assembly applicationAssembly)
    {
        static bool IsPolicyInterface(Type type) =>
            type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IPolicy<>);

        foreach (Type implementationType in applicationAssembly.GetTypes()
                     .Where(type => type is { IsClass: true, IsAbstract: false }))
        {
            Type[] policyInterfaces = implementationType.GetInterfaces()
                .Where(IsPolicyInterface)
                .Distinct()
                .ToArray();

            if (policyInterfaces.Length == 0)
                continue;

            foreach (Type policyInterface in policyInterfaces)
                services.TryAddEnumerable(ServiceDescriptor.Scoped(policyInterface, implementationType));

            services.TryAddScoped(implementationType);
        }

        return services;
    }
}
