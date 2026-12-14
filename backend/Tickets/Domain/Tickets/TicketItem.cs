namespace FrituurApp.Tickets.Domain.Tickets;

/// <summary>One line of a ticket. It only exists inside its <see cref="Ticket"/> and is identified by its line number.</summary>
public sealed class TicketItem
{
    private string[] _extras = [];
    private string[] _without = [];

    public int LineNumber { get; private set; }
    public Guid ProductId { get; private set; }
    public string NameNl { get; private set; }
    public string NameEn { get; private set; }
    public int Quantity { get; private set; }
    public string? Portion { get; private set; }
    public IReadOnlyList<string> Extras => Array.AsReadOnly(_extras);
    public IReadOnlyList<string> Without => Array.AsReadOnly(_without);
    public string? Note { get; private set; }

    // Required by EF Core
    private TicketItem()
    {
        NameNl = null!;
        NameEn = null!;
    }

    private TicketItem(
        int lineNumber,
        Guid productId,
        string nameNl,
        string nameEn,
        int quantity,
        string? portion,
        string[] extras,
        string[] without,
        string? note)
    {
        LineNumber = lineNumber;
        ProductId = productId;
        NameNl = nameNl;
        NameEn = nameEn;
        Quantity = quantity;
        Portion = portion;
        _extras = extras;
        _without = without;
        Note = note;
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
        string? note = null)
    {
        TicketAsserts.EnsureValidItem(lineNumber, productId, nameNl, quantity);

        string cleanNameNl = nameNl.Trim();

        return new TicketItem(
            lineNumber,
            productId,
            cleanNameNl,
            string.IsNullOrWhiteSpace(nameEn) ? cleanNameNl : nameEn.Trim(),
            quantity,
            CleanText(portion),
            CleanList(extras),
            CleanList(without),
            CleanText(note));
    }

    private static string? CleanText(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string[] CleanList(IEnumerable<string>? values) =>
        values is null
            ? []
            : values.Where(value => !string.IsNullOrWhiteSpace(value)).Select(value => value.Trim()).ToArray();
}
