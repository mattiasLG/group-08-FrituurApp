using FrituurApp.Inventory.Infrastructure.Messaging.IntegrationEvents.Messages;
using FrituurApp.Main.Modules;
using Wolverine;

var builder = WebApplication.CreateBuilder(args);

builder.AddModules(builder.Configuration);

WebApplication app = await builder.Build().UseModules();

// Start ASP.NET Core and Wolverine
await app.StartAsync();

// Temporary Wolverine test
using (var scope = app.Services.CreateScope())
{
    var messageBus = scope.ServiceProvider
        .GetRequiredService<IMessageBus>();

    await messageBus.PublishAsync(
    new OrderCreated(
        Guid.NewGuid(),
        Guid.NewGuid(),
        new List<OrderItemDto>
        {
            new(Guid.Parse("01a2609f-1ac3-7a56-9eff-e7e5dd9072ec"), 2)
        }
    )
);
}

// Keep application running
await app.WaitForShutdownAsync();