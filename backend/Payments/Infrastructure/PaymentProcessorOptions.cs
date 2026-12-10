namespace FrituurApp.Payments.Infrastructure;

public sealed class PaymentProcessorOptions
{
    public int SuccessRatePercent { get; set; } = 80;
}
