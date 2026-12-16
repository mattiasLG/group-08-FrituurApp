using System.Net;
using System.Net.Http.Json;
using FrituurApp.Inventory.Application.Contracts.Data;
using FrituurApp.Inventory.Application.Items;
using FrituurApp.Inventory.Infrastructure.WebApi;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Inventory.Api.Tests;

public sealed class InventoryRoutesTests
{
    private sealed class UseCase<TInput, TOutput>(Func<TInput, Task<TOutput>> execute) : IUseCase<TInput, TOutput>
    {
        public TInput? LastInput { get; private set; }
        public Task<TOutput> Execute(TInput input) { LastInput = input; return execute(input); }
    }

    private sealed class UseCase<TInput>(Func<TInput, Task> execute) : IUseCase<TInput>
    {
        public TInput? LastInput { get; private set; }
        public Task Execute(TInput input) { LastInput = input; return execute(input); }
    }

    private static async Task<(WebApplication App, HttpClient Client)> CreateApp(
        UseCase<AddItemInput, Guid>? add = null,
        UseCase<UpdateItemInput, Guid>? update = null,
        UseCase<DeleteItemInput>? delete = null,
        UseCase<GetAllItemsInput, IReadOnlyList<ItemData>>? getAll = null,
        UseCase<IncreaseItemStockInput>? increase = null,
        UseCase<DecreaseItemStockInput>? decrease = null)
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddSingleton<IUseCase<AddItemInput, Guid>>(add ?? new UseCase<AddItemInput, Guid>(_ => Task.FromResult(Guid.NewGuid())));
        builder.Services.AddSingleton<IUseCase<UpdateItemInput, Guid>>(update ?? new UseCase<UpdateItemInput, Guid>(x => Task.FromResult(x.Id)));
        builder.Services.AddSingleton<IUseCase<DeleteItemInput>>(delete ?? new UseCase<DeleteItemInput>(_ => Task.CompletedTask));
        builder.Services.AddSingleton<IUseCase<GetAllItemsInput, IReadOnlyList<ItemData>>>(getAll ?? new UseCase<GetAllItemsInput, IReadOnlyList<ItemData>>(_ => Task.FromResult<IReadOnlyList<ItemData>>([])));
        builder.Services.AddSingleton<IUseCase<IncreaseItemStockInput>>(increase ?? new UseCase<IncreaseItemStockInput>(_ => Task.CompletedTask));
        builder.Services.AddSingleton<IUseCase<DecreaseItemStockInput>>(decrease ?? new UseCase<DecreaseItemStockInput>(_ => Task.CompletedTask));
        var app = builder.Build();
        app.MapRoutes();
        await app.StartAsync();
        return (app, app.GetTestClient());
    }

    [Fact]
    public async Task GetAll_ReturnsOkAndItems()
    {
        var data = new ItemData { Id = Guid.NewGuid(), Name = new() { ["Nl"] = "Frikandel" }, Price = 2.5m };
        var handler = new UseCase<GetAllItemsInput, IReadOnlyList<ItemData>>(_ => Task.FromResult<IReadOnlyList<ItemData>>([data]));
        var (app, client) = await CreateApp(getAll: handler);
        try
        {
            var response = await client.GetAsync("/api/item-inventory/");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var result = await response.Content.ReadFromJsonAsync<List<ItemData>>();
            Assert.Equal(data.Id, Assert.Single(result!).Id);
            Assert.IsType<GetAllItemsInput>(handler.LastInput);
        }
        finally { client.Dispose(); await app.DisposeAsync(); }
    }

    [Fact]
    public async Task AddItem_ReturnsCreatedAndMapsRequest()
    {
        var id = Guid.NewGuid();
        var handler = new UseCase<AddItemInput, Guid>(_ => Task.FromResult(id));
        var (app, client) = await CreateApp(add: handler);
        try
        {
            var body = new
            {
                english = new { name = "Frikandel", description = "Fried snack", ingredients = "Meat" },
                dutch = new { name = "Frikandel", description = "Snack", ingredients = "Vlees" },
                price = 2.5m, stockQuantity = 10, lowStockThreshold = 2, isAvailable = true, allergens = new[] { "Gluten" }
            };
            var response = await client.PostAsJsonAsync("/api/item-inventory/", body);
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            Assert.NotNull(handler.LastInput);
            Assert.Equal("Frikandel", handler.LastInput!.Dutch.Name);
            Assert.Equal("Fried snack", handler.LastInput.English.Description);
            Assert.Equal(10, handler.LastInput.StockQuantity);
            Assert.Equal("Gluten", Assert.Single(handler.LastInput.Allergens));
        }
        finally { client.Dispose(); await app.DisposeAsync(); }
    }

    [Fact]
    public async Task UpdateItem_ReturnsNoContentAndMapsRouteId()
    {
        var id = Guid.NewGuid();
        var handler = new UseCase<UpdateItemInput, Guid>(x => Task.FromResult(x.Id));
        var (app, client) = await CreateApp(update: handler);
        try
        {
            var body = new
            {
                english = new { name = "Bicky", description = "Burger", ingredients = "Beef" },
                dutch = new { name = "Bicky", description = "Broodje", ingredients = "Rund" },
                price = 4.5m, stockQuantity = 7, lowStockThreshold = 2, isAvailable = true, allergens = new[] { "Milk" }
            };
            var response = await client.PutAsJsonAsync($"/api/item-inventory/{id}", body);
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
            Assert.Equal(id, handler.LastInput!.Id);
            Assert.Equal("Bicky", handler.LastInput.Dutch!.Name);
        }
        finally { client.Dispose(); await app.DisposeAsync(); }
    }

    [Fact]
    public async Task DeleteItem_ReturnsNoContentAndMapsRouteId()
    {
        var handler = new UseCase<DeleteItemInput>(_ => Task.CompletedTask);
        var (app, client) = await CreateApp(delete: handler);
        var id = Guid.NewGuid();
        try
        {
            var response = await client.DeleteAsync($"/api/item-inventory/{id}");
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
            Assert.Equal(id, handler.LastInput!.Id);
        }
        finally { client.Dispose(); await app.DisposeAsync(); }
    }

    [Theory]
    [InlineData("increaseStock", true)]
    [InlineData("decreaseStock", false)]
    public async Task StockEndpoints_ReturnNoContentAndMapIdAndAmount(string route, bool isIncrease)
    {
        var id = Guid.NewGuid();
        var inc = new UseCase<IncreaseItemStockInput>(_ => Task.CompletedTask);
        var dec = new UseCase<DecreaseItemStockInput>(_ => Task.CompletedTask);
        var (app, client) = await CreateApp(increase: inc, decrease: dec);
        try
        {
            var response = await client.PostAsJsonAsync($"/api/item-inventory/{route}/{id}", new { amount = 4 });
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
            if (isIncrease) { Assert.Equal(id, inc.LastInput!.Id); Assert.Equal(4, inc.LastInput.Amount); }
            else { Assert.Equal(id, dec.LastInput!.Id); Assert.Equal(4, dec.LastInput.Amount); }
        }
        finally { client.Dispose(); await app.DisposeAsync(); }
    }
}
