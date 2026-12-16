namespace FrituurApp.Tickets.Domain.Tickets;

public sealed class TicketItem
{
    private string[] _extras = [];
    private string[] _without = [];

    public int LineNumber { get; private set; }
    public Guid ProductId { get; private set; }
    public string NameNl { get; private set; } = null!;
    public string NameEn { get; private set; } = null!;
    public int Quantity { get; private set; }
    public string? Portion { get; private set; }
    public IReadOnlyList<string> Extras => _extras;
    public IReadOnlyList<string> Without => _without;
    public string? Note { get; private set; }

    private TicketItem()
    {
    }

    public static TicketItem Create(
        int lineNumber,
        Guid productId,
        string nameNl,
        string? nameEn,
        int quantity,
        string? portion = null,
        IEnumerable<string>? extras = null,
        IEnumerable<string>? without = null,
        string? note = null
    )
    {
        if (lineNumber <= 0)
            throw new TicketDomainException("A line number must be positive.");

        if (productId == Guid.Empty)
            throw new TicketDomainException("A ticket item needs a product id.");

        if (string.IsNullOrWhiteSpace(nameNl))
            throw new TicketDomainException("A ticket item needs a Dutch name.");

        if (quantity <= 0)
            throw new TicketDomainException("The quantity must be positive.");

        string cleanNameNl = nameNl.Trim();

        return new TicketItem
        {
            LineNumber = lineNumber,
            ProductId = productId,
            NameNl = cleanNameNl,
            NameEn = string.IsNullOrWhiteSpace(nameEn) ? cleanNameNl : nameEn.Trim(),
            Quantity = quantity,
            Portion = CleanText(portion),
            _extras = CleanList(extras),
            _without = CleanList(without),
            Note = CleanText(note)
        };
    }

    private static string? CleanText(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private static string[] CleanList(IEnumerable<string>? values)
    {
        if (values is null)
            return [];

        return values
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Select(value => value.Trim())
            .ToArray();
    }
}
