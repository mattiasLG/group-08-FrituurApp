using Aornis;
using FrituurApp.Inventory.Application.Contracts.Ports;
using FrituurApp.Inventory.Application.Items;
using FrituurApp.Inventory.Domain.Items.DomainExceptions;
using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Inventory.Domain.Items.ValueObjects;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Domain;
using FrituurApp.Shared.Domain.ValueObjects;
using FrituurApp.Shared.Exceptions;
using Microsoft.Extensions.Logging.Abstractions;

namespace FrituurApp.Inventory.Application.Tests.Items;

public sealed class UpdateItemTests
{
    private sealed class FakeRepository : IItemRepository
    {
        public Item? Item { get; set; }
        public Task<bool> Exists(ItemId id) => Task.FromResult(Item?.Id == id);
        public Task<Optional<Item>> ById(ItemId id) => Item is not null && Item.Id == id
            ? Task.FromResult(Optional.Of(Item)) : Task.FromResult(Optional<Item>.Empty);
        public Task Save(Item item) { Item = item; return Task.CompletedTask; }
        public Task Remove(Item item) { Item = null; return Task.CompletedTask; }

        public Task<IReadOnlyList<Item>> GetAllItemsAsync(IReadOnlyList<ItemId> ids)
        {
            IReadOnlyList<Item> items = Item is not null && ids.Contains(Item.Id)
                ? [Item]
                : [];

            return Task.FromResult(items);
        }
    }

    private sealed class FakeUnitOfWork : IInventoryUnitOfWork
    {
        public FakeRepository Repository { get; } = new();
        public Item? SavedItem { get; private set; }
        public bool DoCalled { get; private set; }
        public Task Save<TRepository>(IAggregateRoot aggregateRoot) where TRepository : IRepository
        { SavedItem = (Item)aggregateRoot; return Task.CompletedTask; }
        public Task Do() { DoCalled = true; return Task.CompletedTask; }
        public TRepository Repo<TRepository>() where TRepository : IRepository => (TRepository)(object)Repository;
    }

    private static LocalizedText Text(string nl, string en) => LocalizedText.Create(new Dictionary<Language, string>
    { [Language.Nl] = nl, [Language.En] = en });

    private static Item CreateItem() => Item.Create(Text("Frikandel", "Frikandel"), Text("Beschrijving", "Description"),
        Text("Vlees", "Meat"), Price.Create(2.50m), StockQuantity.Create(10), MinimumStockQuantity.Create(2), [Allergen.Create("Gluten")], true);

    [Fact]
    public async Task Execute_UpdatesLocalizedFieldsAndCommits()
    {
        var uow = new FakeUnitOfWork();
        var item = CreateItem();
        uow.Repository.Item = item;
        var sut = new UpdateItem(uow, NullLogger<UpdateItem>.Instance);
        var input = new UpdateItemInput(item.Id.Value,
            new UpdateItemEnglish("Bicky Burger", "Burger", "Beef"),
            new UpdateItemDutch("Bicky Burger", "Broodje", "Rundsvlees"),
            Price: 4.25m, StockQuantity: 8, LowStockThreshold: 3, IsAvailable: false, Allergens: ["Milk"]);

        var result = await sut.Execute(input);

        Assert.Equal(item.Id.Value, result);
        Assert.Equal("Bicky Burger", item.Name.Get(Language.Nl));
        Assert.Equal("Bicky Burger", item.Name.Get(Language.En));
        Assert.Equal("Broodje", item.Description.Get(Language.Nl));
        Assert.Equal("Burger", item.Description.Get(Language.En));
        Assert.Equal("Rundsvlees", item.Ingredients.Get(Language.Nl));
        Assert.Equal("Beef", item.Ingredients.Get(Language.En));
        Assert.Equal(4.25m, item.Price.Amount);
        Assert.Equal(8, item.StockQuantity.Amount);
        Assert.Equal(3, item.MinimumStockQuantity.Amount);
        Assert.False(item.IsAvailable);
        Assert.Equal(Allergen.Create("Milk"), Assert.Single(item.Allergens));
        Assert.Same(item, uow.SavedItem);
        Assert.True(uow.DoCalled);
    }

    [Fact]
    public async Task Execute_UnknownId_ThrowsNotFoundAndDoesNotCommit()
    {
        var uow = new FakeUnitOfWork();
        var sut = new UpdateItem(uow, NullLogger<UpdateItem>.Instance);
        await Assert.ThrowsAsync<NotFoundException>(() => sut.Execute(new UpdateItemInput(Guid.NewGuid())));
        Assert.Null(uow.SavedItem);
        Assert.False(uow.DoCalled);
    }

    [Fact]
    public async Task Execute_InvalidPrice_DoesNotSaveOrCommit()
    {
        var uow = new FakeUnitOfWork();
        var item = CreateItem();
        uow.Repository.Item = item;
        var sut = new UpdateItem(uow, NullLogger<UpdateItem>.Instance);
        await Assert.ThrowsAsync<InvalidPriceException>(() => sut.Execute(new UpdateItemInput(item.Id.Value, Price: -1m)));
        Assert.Null(uow.SavedItem);
        Assert.False(uow.DoCalled);
    }

    [Fact]
    public async Task Execute_InvalidAllergen_DoesNotSaveOrCommit()
    {
        var uow = new FakeUnitOfWork();
        var item = CreateItem();
        uow.Repository.Item = item;
        var sut = new UpdateItem(uow, NullLogger<UpdateItem>.Instance);
        await Assert.ThrowsAsync<InvalidItemAllergensChoiceException>(() => sut.Execute(new UpdateItemInput(item.Id.Value, Allergens: ["bad"] )));
        Assert.Null(uow.SavedItem);
        Assert.False(uow.DoCalled);
    }
}
