using FrituurApp.Main.Modules;
using FrituurApp.Main.Modules.Application;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddModules(builder.Configuration);

// builder.PrintAllDependecies();

WebApplication app = await builder.Build().UseModules();

await app.RunAsync();
