using FrituurApp.Shared.Domain;
using FrituurApp.Shared.Domain.ValueObjects;

namespace FrituurApp.Inventory.Domain.Tests.Items;

public class LocalizedTextTests
{
    [Fact]
    public void Create_WithDutchAndEnglish_ShouldSucceed()
    {
        var values = new Dictionary<Language, string>
        {
            { Language.Nl, "Frikandel" },
            { Language.En, "Fried sausage" }
        };

        var text = LocalizedText.Create(values);

        Assert.Equal("Frikandel", text.Get(Language.Nl));
        Assert.Equal("Fried sausage", text.Get(Language.En));
    }

    [Fact]
    public void Get_WithoutLanguage_ShouldReturnDutch()
    {
        var text = LocalizedText.Create(
            new Dictionary<Language, string>
            {
                { Language.Nl, "Frikandel" },
                { Language.En, "Fried sausage" }
            });

        Assert.Equal("Frikandel", text.Get());
    }

    [Fact]
    public void Create_WithMissingLanguage_ShouldThrowException()
    {
        var values = new Dictionary<Language, string>
        {
            { Language.Nl, "Frikandel" }
        };

        Assert.Throws<InvalidLocalizedTextException>(
            () => LocalizedText.Create(values)
        );
    }

    [Fact]
    public void Create_WithInvalidStringLanguage_ShouldThrowException()
    {
        var values = new Dictionary<string, string>
        {
            { "French", "Saucisse" }
        };

        Assert.Throws<InvalidLanguageException>(
            () => LocalizedText.Create(values)
        );
    }
}
