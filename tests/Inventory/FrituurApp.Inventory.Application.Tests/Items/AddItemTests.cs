using FrituurApp.Inventory.Application.Items;
using FrituurApp.Inventory.Application.Contracts.Ports;
using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Domain;
using FrituurApp.Shared.Domain.ValueObjects;
using FrituurApp.Inventory.Domain.Items.DomainExceptions;
using Microsoft.Extensions.Logging.Abstractions;

namespace FrituurApp.Inventory.Application.Tests.Items;

public sealed class AddItemTests
{
    private sealed class FakeUnitOfWork : IInventoryUnitOfWork
    {
        public IAggregateRoot? SavedAggregate { get; private set; }
        public bool DoCalled { get; private set; }
        public Task Save<TRepository>(IAggregateRoot aggregateRoot) where TRepository : IRepository
        { SavedAggregate = aggregateRoot; return Task.CompletedTask; }
        public Task Do() { DoCalled = true; return Task.CompletedTask; }
        public TRepository Repo<TRepository>() where TRepository : IRepository => throw new NotSupportedException();
    }

    private static AddItemInput ValidInput() => new(
        new AddItemEnglish("Frikandel", "Fried snack", "Meat"),
        new AddItemDutch("Frikandel", "Gefrituurde snack", "Vlees"),
        2.50m, 10, 2, true, ["Gluten"]);

    [Fact]
    public async Task Execute_ValidInput_SavesAndCommitsAndMapsBothLanguages()
    {
        var uow = new FakeUnitOfWork();
        var sut = new AddItem(uow, NullLogger<AddItem>.Instance);
        var id = await sut.Execute(ValidInput());
        var item = Assert.IsType<Item>(uow.SavedAggregate);
        Assert.NotEqual(Guid.Empty, id);
        Assert.Equal(id, item.Id.Value);
        Assert.Equal("Frikandel", item.Name.Get());
        Assert.Equal("Frikandel", item.Name.Get(Language.Nl));
        Assert.Equal("Frikandel", item.Name.Get(Language.En));
        Assert.Equal("Gefrituurde snack", item.Description.Get(Language.Nl));
        Assert.Equal("Fried snack", item.Description.Get(Language.En));
        Assert.Equal("Vlees", item.Ingredients.Get(Language.Nl));
        Assert.Equal("Meat", item.Ingredients.Get(Language.En));
        Assert.True(uow.DoCalled);
    }

    [Fact]
    public async Task Execute_NegativePrice_DoesNotSaveOrCommit()
    {
        var uow = new FakeUnitOfWork();
        var sut = new AddItem(uow, NullLogger<AddItem>.Instance);
        await Assert.ThrowsAsync<InvalidPriceException>(() => sut.Execute(ValidInput() with { Price = -1m }));
        Assert.Null(uow.SavedAggregate);
        Assert.False(uow.DoCalled);
    }

    [Fact]
    public async Task Execute_NegativeStock_DoesNotSaveOrCommit()
    {
        var uow = new FakeUnitOfWork();
        var sut = new AddItem(uow, NullLogger<AddItem>.Instance);
        await Assert.ThrowsAsync<InvalidItemStockAmountException>(() => sut.Execute(ValidInput() with { StockQuantity = -1 }));
        Assert.Null(uow.SavedAggregate);
        Assert.False(uow.DoCalled);
    }

    [Fact]
    public async Task Execute_InvalidAllergen_DoesNotSaveOrCommit()
    {
        var uow = new FakeUnitOfWork();
        var sut = new AddItem(uow, NullLogger<AddItem>.Instance);
        await Assert.ThrowsAsync<InvalidItemAllergensChoiceException>(() => sut.Execute(ValidInput() with { Allergens = ["not-an-allergen"] }));
        Assert.Null(uow.SavedAggregate);
        Assert.False(uow.DoCalled);
    }
}
