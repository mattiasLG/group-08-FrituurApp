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

public class IncreaseItemStockTests
{
    private sealed class FakeItemRepository : IItemRepository
    {
        public Item? ExistingItem { get; set; }

        public Task<bool> Exists(ItemId id)
        {
            return Task.FromResult(ExistingItem?.Id == id);
        }

        public Task<Optional<Item>> ById(ItemId id)
        {
            if (ExistingItem is null || ExistingItem.Id != id)
            {
                return Task.FromResult(Optional<Item>.Empty);
            }

            return Task.FromResult(Optional.Of(ExistingItem));
        }

        public Task Save(Item item)
        {
            ExistingItem = item;
            return Task.CompletedTask;
        }

        public Task Remove(Item item)
        {
            ExistingItem = null;
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<Item>> GetAllItemsAsync(IReadOnlyList<ItemId> ids)
        {
            IReadOnlyList<Item> items = ExistingItem is not null && ids.Contains(ExistingItem.Id)
                ? [ExistingItem]
                : [];

            return Task.FromResult(items);
        }
    }

    private sealed class FakeUnitOfWork : IInventoryUnitOfWork
    {
        public FakeItemRepository Repository { get; } = new();

        public Item? SavedItem { get; private set; }

        public bool DoCalled { get; private set; }

        public Task Save<TRepository>(IAggregateRoot aggregateRoot)
            where TRepository : IRepository
        {
            SavedItem = (Item)aggregateRoot;
            return Task.CompletedTask;
        }

        public Task Do()
        {
            DoCalled = true;
            return Task.CompletedTask;
        }

        public TRepository Repo<TRepository>()
            where TRepository : IRepository
        {
            return (TRepository)(object)Repository;
        }
    }

    private static LocalizedText CreateText(string nl, string en)
    {
        return LocalizedText.Create(
            new Dictionary<string, string>
            {
                ["Nl"] = nl,
                ["En"] = en
            });
    }

    private static Item CreateValidItem()
    {
        return Item.Create(
            CreateText("Frikandel", "Frikandel"),
            CreateText("Beschrijving", "Description"),
            CreateText("Vlees", "Meat"),
            Price.Create(2.50m),
            StockQuantity.Create(10),
            MinimumStockQuantity.Create(2),
            [Allergen.Create("Gluten")],
            true
        );
    }

    [Fact]
    public async Task Execute_WithExistingItem_ShouldIncreaseStockAndCommit()
    {
        var uow = new FakeUnitOfWork();
        var item = CreateValidItem();

        uow.Repository.ExistingItem = item;

        var useCase = new IncreaseItemStock(
            uow,
            NullLogger<IncreaseItemStock>.Instance
        );

        await useCase.Execute(
            new IncreaseItemStockInput(item.Id.Value, 5)
        );

        Assert.Equal(15, item.StockQuantity.Amount);
        Assert.Same(item, uow.SavedItem);
        Assert.True(uow.DoCalled);
    }

    [Fact]
    public async Task Execute_WithUnknownItem_ShouldThrowNotFoundException()
    {
        var uow = new FakeUnitOfWork();

        var useCase = new IncreaseItemStock(
            uow,
            NullLogger<IncreaseItemStock>.Instance
        );

        await Assert.ThrowsAsync<NotFoundException>(
            () => useCase.Execute(
                new IncreaseItemStockInput(Guid.NewGuid(), 5)
            )
        );

        Assert.Null(uow.SavedItem);
        Assert.False(uow.DoCalled);
    }

    [Fact]
    public async Task Execute_WithNegativeAmount_ShouldThrowAndNotCommit()
    {
        var uow = new FakeUnitOfWork();
        var item = CreateValidItem();

        uow.Repository.ExistingItem = item;

        var useCase = new IncreaseItemStock(
            uow,
            NullLogger<IncreaseItemStock>.Instance
        );

        await Assert.ThrowsAsync<InvalidItemChangedAmountException>(
            () => useCase.Execute(
                new IncreaseItemStockInput(item.Id.Value, -5)
            )
        );

        Assert.Equal(10, item.StockQuantity.Amount);
        Assert.Null(uow.SavedItem);
        Assert.False(uow.DoCalled);
    }
}
