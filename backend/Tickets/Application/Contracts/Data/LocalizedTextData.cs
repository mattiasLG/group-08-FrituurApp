namespace FrituurApp.Tickets.Application.Contracts.Data;

public sealed record LocalizedTextData
{
    public string Nl { get; init; } = string.Empty;
    public string En { get; init; } = string.Empty;
}
