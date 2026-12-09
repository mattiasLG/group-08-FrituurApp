namespace FrituurApp.Payments.Infrastructure.ExternalServices;

public sealed class PaymentProcessorOptions
{
    public const string SectionName = "Payments";

    public int SuccessRatePercent { get; set; } = 80;
}
