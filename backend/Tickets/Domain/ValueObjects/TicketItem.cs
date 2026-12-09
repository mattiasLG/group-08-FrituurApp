using FrituurApp.Tickets.Domain.Enums;
using FrituurApp.Tickets.Domain.Exceptions;

namespace FrituurApp.Tickets.Domain.ValueObjects;

public sealed class TicketItem
{
    public int LineNumber { get; private set; }
    public Guid ProductId { get; private set; }
    public string NameNl { get; private set; }
    public string NameEn { get; private set; }
    public int Quantity { get; private set; }
    public string? Portion { get; private set; }
    private string[] _extras = [];
    public IReadOnlyList<string> Extras => Array.AsReadOnly(_extras);
    private string[] _without = [];
    public IReadOnlyList<string> Without => Array.AsReadOnly(_without);
    public string? Note { get; private set; }

    private TicketItem()
    {
        NameNl = null!;
        NameEn = null!;
        _extras = [];
        _without = [];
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
        string? note
    )
    {
        LineNumber = lineNumber;
        ProductId = productId;
        NameNl = nameNl;
        NameEn = nameEn;
        Quantity = quantity;
        Portion = portion;
        _extras = extras.ToArray();
        _without = without.ToArray();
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
        string? note = null
    )
    {
        if (lineNumber <= 0)
        {
            throw new TicketDomainException("A line number must be positive.");
        }
        if (productId == Guid.Empty)
        {
            throw new TicketDomainException("A ticket item neds a product id.");
        }
        if (string.IsNullOrWhiteSpace(nameNl))
        {
            throw new TicketDomainException("a ticket needs a Dutch name.");
        }
        if (quantity <= 0)
        {
            throw new TicketDomainException("The quantity must be positive.");
        }

        var cleanNameNl = nameNl.Trim();

        return new TicketItem(
            lineNumber,
            productId,
            cleanNameNl,
            string.IsNullOrWhiteSpace(nameEn) ? cleanNameNl : nameEn.Trim(),
            quantity,
            CleanText(portion),
            CleanList(extras),
            CleanList(without),
            CleanText(note)
        );
    }

    public string GetName(Language language)
    {
        return language == Language.En ? NameEn : NameNl;
    }

    private static string? CleanText(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private static string[] CleanList(IEnumerable<string>? values)
    {
        if (values is null)
            return [];
        return values.Where(value => !string.IsNullOrWhiteSpace(value)).Select(value => value.Trim()).ToArray();
    }
}
