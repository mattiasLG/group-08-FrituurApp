using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Shared.Infrastructure.WebApi;

public static class WebApiExtensions
{
    public static IServiceCollection AddWebApiValidation(this IServiceCollection services)
    {
        return services.AddValidation();
    }
}
