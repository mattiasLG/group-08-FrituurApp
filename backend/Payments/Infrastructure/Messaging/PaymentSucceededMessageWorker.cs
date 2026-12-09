using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Payments.Infrastructure.Messaging;

public sealed class PaymentSucceededMessageWorker(
    PaymentSucceededMessageQueue queue,
    ILogger<PaymentSucceededMessageWorker> logger
) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var payment in queue.Reader.ReadAllAsync(stoppingToken))
        {
            logger.LogInformation(
                "Queued kitchen order notification for payment {PaymentId}, order {OrderId}.",
                payment.PaymentId.Value,
                payment.OrderId);
        }
    }
}
