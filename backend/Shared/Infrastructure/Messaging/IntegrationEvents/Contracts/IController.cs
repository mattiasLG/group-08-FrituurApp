namespace FrituurApp.Shared.Infrastructure.Messaging.IntegrationEvents.Contracts;

public interface IController<in Context>
{
    Task Handle(Context context);
}
