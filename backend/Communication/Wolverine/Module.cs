using FrituurApp.Shared.Domain;
using Wolverine;
using Wolverine.EntityFrameworkCore;

namespace FrituurApp.Communication.Wolverine;

public static class CommunicationConfiguration
{
    public static void Configure(WolverineOptions options)
    {
        options.PublishDomainEventsFromEntityFrameworkCore<IAggregateRoot>(
            x => x.DomainEvents
        );

        // Global Wolverine configuration will live here.
    }
}