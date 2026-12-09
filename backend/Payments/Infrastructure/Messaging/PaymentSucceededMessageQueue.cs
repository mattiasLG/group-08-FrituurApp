using System.Threading.Channels;
using FrituurApp.Payments.Domain.Payments.Events;

namespace FrituurApp.Payments.Infrastructure.Messaging;

/// <summary>In-memory queue between the payment policy and the kitchen worker.</summary>
public sealed class PaymentSucceededMessageQueue
{
    private readonly Channel<PaymentSucceeded> _channel = Channel.CreateBounded<PaymentSucceeded>(
        new BoundedChannelOptions(100)
        {
            FullMode = BoundedChannelFullMode.Wait,
            SingleReader = true,
            SingleWriter = false
        });

    public ChannelReader<PaymentSucceeded> Reader => _channel.Reader;

    public ValueTask Publish(PaymentSucceeded payment, CancellationToken cancellationToken) =>
        _channel.Writer.WriteAsync(payment, cancellationToken);
}
