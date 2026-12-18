using Aornis;
using FrituurApp.Inventory.Application.Contracts.Ports;
using FrituurApp.Inventory.Application.Items;
using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Inventory.Domain.Items.ValueObjects;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Domain;
using FrituurApp.Shared.Domain.ValueObjects;
using FrituurApp.Shared.Exceptions;
using Microsoft.Extensions.Logging.Abstractions;
using FrituurApp.Inventory.Domain.Items.DomainExceptions;

namespace FrituurApp.Inventory.Application.Tests.Items;

public sealed class StockUseCaseBoundaryTests
{
    private sealed class Repository(Item item) : IItemRepository
    {
        public Item? Current { get; private set; } = item;
        public Task<bool> Exists(ItemId id) => Task.FromResult(Current?.Id == id);
        public Task<Optional<Item>> ById(ItemId id) => Current is not null && Current.Id == id ? Task.FromResult(Optional.Of(Current)) : Task.FromResult(Optional<Item>.Empty);
        public Task Save(Item aggregate) { Current = aggregate; return Task.CompletedTask; }
        public Task Remove(Item aggregate) { Current = null; return Task.CompletedTask; }

        public Task<IReadOnlyList<Item>> GetAllItemsAsync(IReadOnlyList<ItemId> ids)
        {
            IReadOnlyList<Item> items = Current is not null && ids.Contains(Current.Id)
                ? [Current]
                : [];

            return Task.FromResult(items);
        }
    }

    private sealed class UnitOfWork(Repository repository) : IInventoryUnitOfWork
    {
        public bool Saved { get; private set; }
        public bool Committed { get; private set; }
        public Task Save<TRepository>(IAggregateRoot aggregateRoot) where TRepository : IRepository { Saved = true; return Task.CompletedTask; }
        public Task Do() { Committed = true; return Task.CompletedTask; }
        public TRepository Repo<TRepository>() where TRepository : IRepository => (TRepository)(object)repository;
    }

    private static Item CreateItem() => Item.Create(
        LocalizedText.Create(new Dictionary<Language, string> { [Language.Nl] = "Snack", [Language.En] = "Snack" }),
        LocalizedText.Create(new Dictionary<Language, string> { [Language.Nl] = "Beschrijving", [Language.En] = "Description" }),
        LocalizedText.Create(new Dictionary<Language, string> { [Language.Nl] = "Vlees", [Language.En] = "Meat" }),
        Price.Create(2m), StockQuantity.Create(5), MinimumStockQuantity.Create(1),
        [Allergen.Gluten()], true);
    [Fact]
    public async Task IncreaseStock_ZeroAmount_LeavesQuantityAndCommits()
    {
        var item = CreateItem(); var uow = new UnitOfWork(new Repository(item));
        await new IncreaseItemStock(uow, NullLogger<IncreaseItemStock>.Instance).Execute(new(item.Id.Value, 0));
        Assert.Equal(5, item.StockQuantity.Amount); Assert.True(uow.Saved); Assert.True(uow.Committed);
    }

    [Fact]
    public async Task DecreaseStock_ToZero_IsAllowedAndCommits()
    {
        var item = CreateItem(); var uow = new UnitOfWork(new Repository(item));
        await new DecreaseItemStock(uow, NullLogger<DecreaseItemStock>.Instance).Execute(new(item.Id.Value, 5));
        Assert.Equal(0, item.StockQuantity.Amount); Assert.True(uow.Saved); Assert.True(uow.Committed);
    }

    [Fact]
    public async Task DecreaseStock_NegativeAmount_DoesNotSaveOrCommit()
    {
        var item = CreateItem(); var uow = new UnitOfWork(new Repository(item));
        await Assert.ThrowsAsync<InvalidItemChangedAmountException>(() => new DecreaseItemStock(uow, NullLogger<DecreaseItemStock>.Instance).Execute(new(item.Id.Value, -1)));
        Assert.Equal(5, item.StockQuantity.Amount); Assert.False(uow.Saved); Assert.False(uow.Committed);
    }
}
