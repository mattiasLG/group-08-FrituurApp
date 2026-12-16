using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Wolverine.Runtime.Handlers;

namespace FrituurApp.Communication.Wolverine.ExtensionMethodes;

public static class WolverineExtensions
{
    public static void ListWolverineHandlers(this IServiceProvider services)
    {
        var lifetime = services.GetRequiredService<IHostApplicationLifetime>();

        lifetime.ApplicationStarted.Register(() =>
        {
            var graph = services.GetRequiredService<HandlerGraph>();

            Console.WriteLine();
            Console.WriteLine("========== WOLVERINE HANDLERS ==========");

            var chains = graph.AllChains().ToList();

            foreach (var chain in chains)
            {
                Console.WriteLine(chain);
            }

            Console.WriteLine($"Total handler chains: {chains.Count}");
            Console.WriteLine("========================================");
        });
    }
}