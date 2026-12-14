using FrituurApp.Communication.Wolverine;
using Microsoft.Extensions.Hosting;
using Wolverine;

namespace FrituurApp.Main.Modules.Messaging;

public static class MessagingModule
{
    public static IHostBuilder AddWolverineModule(
        this IHostBuilder hostBuilder)
    {
        return hostBuilder.UseWolverine(options =>
        {
            CommunicationConfiguration.Configure(options);
        });
    }
}