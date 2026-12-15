using FrituurApp.Accounts.Main;
using FrituurApp.Inventory.Main.Modules.WebApi;
using FrituurApp.Orders.Main.Modules.WebApi;
using FrituurApp.Orders.Infrastructure.WebApi.Controllers.Order;
using FrituurApp.Payments.Infrastructure.WebApi.Controllers;
using FrituurApp.Shared.Infrastructure.WebApi;
using FrituurApp.Tickets.Main;
using Microsoft.OpenApi;

namespace FrituurApp.Main.Modules.WebApi;

public static class WebApiModule
{
    public static IServiceCollection AddWebApiModule(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.AddControllers()
            .AddApplicationPart(typeof(PlaceOrderController).Assembly)
            .AddApplicationPart(typeof(PaymentController).Assembly);
        services.AddHealthChecks();
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();
        services.AddCors(options =>
        {
            options.AddDefaultPolicy(builder =>
            {
                builder
                    .WithExposedHeaders("*")
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowAnyOrigin();
            });
        });

        services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer((document, context, cancellationToken) =>
            {
                document.Info.Title = configuration["WebApi:Title"];
                document.Info.Version = configuration["WebApi:Version"];
                document.Info.Description = configuration["WebApi:Description"];
                document.Info.Contact = new OpenApiContact
                {
                    Name = configuration["WebApi:Contact:Name"],
                    Email = configuration["WebApi:Contact:Email"]
                };
                return Task.CompletedTask;
            });
        });

        return services;
    }

    public static WebApplication UseWebApiModule(this WebApplication app)
    {
        app.UseExceptionHandler();
        app.UseCors();
        app.UseAuthentication();
        app.UseAuthorization();

        string specificationName = (app.Configuration["WebApi:Version"] ?? "v1")
            + (app.Configuration["WebApi:Format"] ?? ".yaml");

        string specificationPath = app.Configuration["WebApi:Url"] ?? "/openapi/";

        string specificationFullPath = specificationPath + specificationName;

        app.MapOpenApi(specificationFullPath);

        if (!app.Environment.IsProduction())
        {
            app.UseSwaggerUI(options => options.SwaggerEndpoint(specificationFullPath, specificationName));
        }

        app.UseHttpsRedirection();
        app.MapHealthChecks("/health");
        app.AddInventoryRoutes();
        app.MapOrdersModule();
        app.MapTicketsModule();
        app.MapAccountsModule();

        return app;
        }
}