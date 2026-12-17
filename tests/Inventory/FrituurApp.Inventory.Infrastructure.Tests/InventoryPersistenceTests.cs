using Aornis;
using FrituurApp.Inventory.Application.Contracts.Data;
using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Inventory.Domain.Items.ValueObjects;
using FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Configuration.Vendors;
using FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Queries;
using FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Repositories;
using FrituurApp.Shared.Domain.ValueObjects;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Interceptors;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

namespace FrituurApp.Inventory.Infrastructure.Tests;

[Collection(PostgreSqlInventoryCollection.Name)]
public sealed class InventoryPersistenceTests(PostgreSqlInventoryFixture fixture)
{
    private IConfiguration Configuration(string schema)
    {
        var connectionString = fixture.ConnectionString + $";Search Path={schema}";

        var builder = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Inventory:Database:ConnectionString"] = connectionString,
                ["Inventory:Database:Username"] = "inventory_test",
                ["Inventory:Database:Password"] = "inventory_test_password"
            });

        return builder.Build();
    }

    private static Item CreateItem(Guid? id = null) => Item.Create(
        LocalizedText.Create(new Dictionary<Language, string>
        {
            [Language.Nl] = "Frikandel",
            [Language.En] = "Fried sausage"
        }),
        LocalizedText.Create(new Dictionary<Language, string>
        {
            [Language.Nl] = "Snack",
            [Language.En] = "Snack"
        }),
        LocalizedText.Create(new Dictionary<Language, string>
        {
            [Language.Nl] = "Vlees",
            [Language.En] = "Meat"
        }),
        Price.Create(2.50m),
        StockQuantity.Create(12),
        MinimumStockQuantity.Create(3),
        [Allergen.Gluten(), Allergen.Mustard()],
        true,
        id is null ? null : new ItemId(id.Value));

    private PostgresDomainDbContext CreateDomainContext()
    {
        var interceptor = new PublishDomainEventsInterceptor(
            new TestDomainEventPublisher(),
            NullLogger<PublishDomainEventsInterceptor>.Instance);

        return new PostgresDomainDbContext(
            interceptor,
            Configuration("inventory_domain"));
    }

    [Fact]
    public async Task ItemRepository_SaveAndRead_PersistsFullAggregate()
    {
        await using var context = CreateDomainContext();

        await context.Database.EnsureCreatedAsync();

        var repository = new ItemRepository(context);
        var item = CreateItem();

        await repository.Save(item);

        var loaded = (await repository.ById(item.Id))
            .OrElseThrow(() => new InvalidOperationException(
                "Saved item could not be read back."));

        Assert.Equal(item.Id, loaded.Id);
        Assert.Equal("Frikandel", loaded.Name.Get(Language.Nl));
        Assert.Equal("Fried sausage", loaded.Name.Get(Language.En));
        Assert.Equal("Vlees", loaded.Ingredients.Get(Language.Nl));
        Assert.Equal(2.50m, loaded.Price.Amount);
        Assert.Equal(12, loaded.StockQuantity.Amount);
        Assert.Equal(3, loaded.MinimumStockQuantity.Amount);
        Assert.Equal(2, loaded.Allergens.Count);
        Assert.True(loaded.IsAvailable);
    }

    [Fact]
    public async Task ItemRepository_UpdateAndRemove_PersistsChanges()
    {
        await using var context = CreateDomainContext();

        await context.Database.EnsureCreatedAsync();

        var repository = new ItemRepository(context);
        var item = CreateItem();

        await repository.Save(item);

        item.IncreaseStock(5);

        await repository.Save(item);

        var updated = (await repository.ById(item.Id))
            .OrElseThrow(() => new InvalidOperationException(
                "Saved item could not be read back."));

        Assert.Equal(17, updated.StockQuantity.Amount);

        await repository.Remove(updated);

        Assert.False(await repository.Exists(item.Id));
    }

    [Fact]
    public async Task GetAllItemsQuery_ReturnsMappedReadModels()
    {
        await using var context =
            new PostgresQueryDbContext(Configuration("inventory_query"));

        await context.Database.EnsureCreatedAsync();

        var expected = new ItemData
        {
            Id = Guid.NewGuid(),
            Name = new() { ["Nl"] = "Bicky", ["En"] = "Bicky" },
            Description = new() { ["Nl"] = "Broodje", ["En"] = "Burger" },
            Ingredients = new() { ["Nl"] = "Rund", ["En"] = "Beef" },
            Price = 4.25m,
            StockQuantity = 8,
            MinimumStockQuantity = 2,
            Allergens = ["Gluten", "Milk"],
            IsAvailable = true
        };

        context.Item.Add(expected);

        await context.SaveChangesAsync();

        var result = await new GetAllItemsQuery(context).Fetch();

        var actual = Assert.Single(result);

        Assert.Equal(expected.Id, actual.Id);
        Assert.Equal("Bicky", actual.Name["Nl"]);
        Assert.Equal("Beef", actual.Ingredients["En"]);
        Assert.Equal(4.25m, actual.Price);
        Assert.Equal(8, actual.StockQuantity);
        Assert.Equal(new[] { "Gluten", "Milk" }, actual.Allergens);
    }
}