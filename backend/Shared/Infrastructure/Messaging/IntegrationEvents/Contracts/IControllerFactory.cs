namespace FrituurApp.Shared.Infrastructure.Messaging.IntegrationEvents.Contracts;

public interface IControllerFactory
{
    IController<ConsumerContext> CreateController(ConsumerContext consumerContext);
}
