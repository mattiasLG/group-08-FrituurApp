using FrituurApp.Shared.Domain.DomainEvents;
using FrituurApp.Shared.Infrastructure.Messaging.DomainEvents;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Inventory.Infrastructure.Messaging.DomainEvents;

public sealed class DomainEventPublisher(IList<IDomainEventListener> listeners, ILogger<DomainEventPublisher> logger) : GenericDomainEventPublisher(listeners, logger)
{
}