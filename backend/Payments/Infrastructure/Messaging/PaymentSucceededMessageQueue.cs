using System.Threading.Channels;
using FrituurApp.Payments.Domain.Events;

namespace FrituurApp.Payments.Infrastructure.Messaging;

public sealed class PaymentSucceededMessageQueue
{
    private readonly Channel<PaymentSucceededEvent> _channel =
        Channel.CreateBounded<PaymentSucceededEvent>(
            new BoundedChannelOptions(100)
            {
                FullMode = BoundedChannelFullMode.Wait,
                SingleReader = true,
                SingleWriter = false
            });

    public ChannelReader<PaymentSucceededEvent> Reader => _channel.Reader;

    public ValueTask PublishAsync(
        PaymentSucceededEvent payment,
        CancellationToken cancellationToken)
    {
        return _channel.Writer.WriteAsync(payment, cancellationToken);
    }
}
