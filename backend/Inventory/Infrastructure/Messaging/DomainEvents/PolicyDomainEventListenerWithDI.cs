using FrituurApp.Shared.Domain.DomainEvents;
using FrituurApp.Shared.Infrastructure.Messaging.DomainEvents;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Inventory.Infrastructure.Messaging.DomainEvents;

public sealed class PolicyDomainEventListenerWithDI(IList<IDomainEventListener> listeners, ILogger<PolicyDomainEventListenerWithDI> logger) : GenericDomainEventPublisher(listeners, logger)
{
}