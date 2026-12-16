using FrituurApp.Shared.Domain;
using Wolverine;
using Wolverine.EntityFrameworkCore;

namespace FrituurApp.Communication.Wolverine;

public static class CommunicationConfiguration
{
    public static void Configure(WolverineOptions options)
    {
        options.ServiceName = "FrituurApp";
        options.Discovery.DisableConventionalDiscovery();

        options.UseEntityFrameworkCoreTransactions();

        options.PublishDomainEventsFromEntityFrameworkCore<IAggregateRoot>(
            x => x.DomainEvents
        );
    }
}