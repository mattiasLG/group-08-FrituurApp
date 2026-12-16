using FrituurApp.Main.Modules;

var builder = WebApplication.CreateBuilder(args);

builder.AddModules(builder.Configuration);

WebApplication app = await builder.Build().UseModules();

await app.StartAsync();

// Keep application running
await app.WaitForShutdownAsync();