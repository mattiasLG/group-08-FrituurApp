using FrituurApp.Shared.Domain;
using Wolverine;
using Wolverine.EntityFrameworkCore;

namespace FrituurApp.Communication.Wolverine;

public static class CommunicationModuleExtensions
{
    public static WolverineOptions AddCommunicationModule(
        this WolverineOptions options)
    {
        options.ServiceName = "FrituurApp";

        options.UseEntityFrameworkCoreTransactions();

        options.PublishDomainEventsFromEntityFrameworkCore<IAggregateRoot>(
            x => x.DomainEvents
        );

        return options;
    }
}