
using FrituurApp.Inventory.Application.Contracts.Data;
using FrituurApp.Inventory.Application.Contracts.Ports;
using FrituurApp.Inventory.Application.Items;

namespace FrituurApp.Inventory.Application.Tests.Items;

public class GetAllItemsTests
{
    private sealed class FakeGetAllItems : IGetAllItems
    {
        public IReadOnlyList<ItemData> Items { get; set; } = [];

        public bool FetchCalled { get; private set; }

        public Task<IReadOnlyList<ItemData>> Fetch()
        {
            FetchCalled = true;
            return Task.FromResult(Items);
        }
    }

    private static ItemData CreateItemData(
        string name,
        decimal price,
        int stockQuantity)
    {
        return new ItemData
        {
            Id = Guid.NewGuid(),
            Name = new Dictionary<string, string>
            {
                ["Nl"] = name,
                ["En"] = name
            },
            Description = new Dictionary<string, string>
            {
                ["Nl"] = "Beschrijving",
                ["En"] = "Description"
            },
            Ingredients = new Dictionary<string, string>
            {
                ["Nl"] = "Vlees",
                ["En"] = "Meat"
            },
            Price = price,
            StockQuantity = stockQuantity,
            MinimumStockQuantity = 2,
            Allergens = ["Gluten"],
            IsAvailable = true
        };
    }

    [Fact]
    public async Task Execute_WhenItemsExist_ShouldReturnAllItems()
    {
        var items = new List<ItemData>
        {
            CreateItemData("Frikandel", 2.50m, 10),
            CreateItemData("Bicky Burger", 4.50m, 5)
        };

        var query = new FakeGetAllItems
        {
            Items = items
        };

        var useCase = new GetAllItems(query);

        var result = await useCase.Execute(new GetAllItemsInput());

        Assert.Equal(2, result.Count);
        Assert.Same(items, result);
        Assert.Equal("Frikandel", result[0].Name["Nl"]);
        Assert.Equal("Bicky Burger", result[1].Name["Nl"]);
        Assert.True(query.FetchCalled);
    }

    [Fact]
    public async Task Execute_WhenNoItemsExist_ShouldReturnEmptyList()
    {
        var query = new FakeGetAllItems
        {
            Items = []
        };

        var useCase = new GetAllItems(query);

        var result = await useCase.Execute(new GetAllItemsInput());

        Assert.Empty(result);
        Assert.True(query.FetchCalled);
    }
}
