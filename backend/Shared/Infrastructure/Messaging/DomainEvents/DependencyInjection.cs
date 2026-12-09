using FrituurApp.Shared.Domain.DomainEvents;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Interceptors;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FrituurApp.Shared.Infrastructure.Messaging.DomainEvents;

public static class DependencyInjection
{
    public static IServiceCollection AddDomainEventServices(this IServiceCollection services)
    {
        services.TryAddScoped<IDomainEventPublisher, DomainEventPublisher>();
        services.TryAddEnumerable(ServiceDescriptor.Scoped<IDomainEventListener, PolicyDomainEventListenerWithDI>());
        services.TryAddScoped<PublishDomainEventsInterceptor>();
        return services;
    }
}
