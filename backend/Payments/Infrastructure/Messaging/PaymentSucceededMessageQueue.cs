using System.Threading.Channels;
using FrituurApp.Payments.Domain.Events;

namespace FrituurApp.Payments.Infrastructure.Messaging;

public sealed class PaymentSucceededMessageQueue
{
    private readonly Channel<PaymentResultEvent> _channel =
        Channel.CreateBounded<PaymentResultEvent>(
            new BoundedChannelOptions(100)
            {
                FullMode = BoundedChannelFullMode.Wait,
                SingleReader = true,
                SingleWriter = false
            });

    public ChannelReader<PaymentResultEvent> Reader => _channel.Reader;

    public ValueTask PublishAsync(
        PaymentResultEvent payment,
        CancellationToken cancellationToken)
    {
        return _channel.Writer.WriteAsync(payment, cancellationToken);
    }
}
