using System.Net;
using System.Net.Http.Json;
using FrituurApp.Orders.Application.Contracts.Data;
using FrituurApp.Orders.Application.Orders;
using FrituurApp.Orders.Infrastructure.WebApi;
using FrituurApp.Orders.Infrastructure.WebApi.Controllers.Order;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Orders.Api.Tests;

public sealed class OrderControllerTests
{
    private sealed class CreateUseCase(Guid result) : IUseCase<CreateOrderInput, Guid>
    {
        public CreateOrderInput? Received { get; private set; }
        public Task<Guid> Execute(CreateOrderInput input) { Received = input; return Task.FromResult(result); }
    }

    private sealed class UpdateUseCase : IUseCase<UpdateOrderInput, Guid>
    {
        public UpdateOrderInput? Received { get; private set; }
        public Task<Guid> Execute(UpdateOrderInput input) { Received = input; return Task.FromResult(input.Id); }
    }

    private sealed class DeleteUseCase : IUseCase<DeleteOrderInput>
    {
        public DeleteOrderInput? Received { get; private set; }
        public Task Execute(DeleteOrderInput input) { Received = input; return Task.CompletedTask; }
    }

    private sealed class GetAllUseCase(IReadOnlyList<OrderData> result) : IUseCase<GetAllOrdersInput, IReadOnlyList<OrderData>>
    {
        public Task<IReadOnlyList<OrderData>> Execute(GetAllOrdersInput input) => Task.FromResult(result);
    }

    private sealed class GetByIdUseCase(OrderData result) : IUseCase<GetOrderByIdInput, OrderData>
    {
        public Guid? ReceivedId { get; private set; }
        public Task<OrderData> Execute(GetOrderByIdInput input) { ReceivedId = input.OrderId; return Task.FromResult(result); }
    }

    [Fact]
    public async Task CreateOrder_MapsBodyAndReturnsCreated()
    {
        var id = Guid.NewGuid();
        var useCase = new CreateUseCase(id);
        var pickup = DateTime.Now.AddHours(1);
        var body = new CreateOrderBody([new CreateOrderItem(Guid.NewGuid(), 3.5m, 2)], "Customer", "customer@example.com", "Pickup", pickup, "");
        var result = await CreateOrderController.Invoke(new CreateOrderRequest(body, useCase));
        Assert.IsType<Created>(result.Result);
        Assert.NotNull(useCase.Received);
        Assert.Equal("Customer", useCase.Received.CustomerName);
        Assert.Equal(3.5m, Assert.Single(useCase.Received.Items).Price);
        Assert.Equal(id, Guid.Parse(((Created)result.Result).Location!));
    }

    [Fact]
    public async Task UpdateOrder_MapsRouteAndOptionalBodyFields()
    {
        var id = Guid.NewGuid();
        var useCase = new UpdateUseCase();
        var body = new UpdateOrderBody([new UpdateOrderItem(Guid.NewGuid(), 4m, 3)], "Updated", null, null, null, null);
        var result = await UpdateOrderController.Invoke(new UpdateOrderRequest(body, useCase, id));
        Assert.IsType<NoContent>(result.Result);
        Assert.NotNull(useCase.Received);
        Assert.Equal(id, useCase.Received.Id);
        Assert.Equal("Updated", useCase.Received.CustomerName);
        Assert.Equal(3, Assert.Single(useCase.Received.Items!).Quantity);
    }

    [Fact]
    public async Task DeleteOrder_MapsRouteIdAndReturnsNoContent()
    {
        var id = Guid.NewGuid();
        var useCase = new DeleteUseCase();
        var result = await DeleteOrderController.Invoke(new DeleteOrderRequest(useCase, id));
        Assert.IsType<NoContent>(result.Result);
        Assert.Equal(id, useCase.Received!.Id);
    }

    [Fact]
    public async Task GetAllOrders_ReturnsQueryResult()
    {
        IReadOnlyList<OrderData> orders = [new(Guid.NewGuid(), [], 0m, new("Customer", "customer@example.com"), new("Pickup", DateTime.Now.AddHours(1), ""), "Pending")];
        var result = await GetAllOrdersController.Invoke(new GetAllOrdersRequest(new GetAllUseCase(orders)));
        Assert.Same(orders, result.Value);
    }

    [Fact]
    public async Task GetOrderById_PassesRouteIdAndReturnsOrder()
    {
        var id = Guid.NewGuid();
        var order = new OrderData(id, [], 0m, new("Customer", "customer@example.com"), new("Pickup", DateTime.Now.AddHours(1), ""), "Pending");
        var useCase = new GetByIdUseCase(order);
        var result = await GetOrderByIdController.Invoke(new GetOderByIdRequest(useCase, id));
        Assert.Same(order, result.Value);
        Assert.Equal(id, useCase.ReceivedId);
    }

    [Fact]
    public async Task MappedRoutes_HandleOrderHttpRequests()
    {
        var id = Guid.NewGuid();
        IReadOnlyList<OrderData> orders = [new(id, [], 0m, new("Customer", "customer@example.com"), new("Pickup", DateTime.Now.AddHours(1), ""), "Pending")];
        var create = new CreateUseCase(id);
        var update = new UpdateUseCase();
        var delete = new DeleteUseCase();
        var getAll = new GetAllUseCase(orders);
        var getById = new GetByIdUseCase(orders[0]);

        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddSingleton<IUseCase<CreateOrderInput, Guid>>(create);
        builder.Services.AddSingleton<IUseCase<UpdateOrderInput, Guid>>(update);
        builder.Services.AddSingleton<IUseCase<DeleteOrderInput>>(delete);
        builder.Services.AddSingleton<IUseCase<GetAllOrdersInput, IReadOnlyList<OrderData>>>(getAll);
        builder.Services.AddSingleton<IUseCase<GetOrderByIdInput, OrderData>>(getById);
        var app = builder.Build();
        app.MapRoutes();
        await app.StartAsync();
        using var client = app.GetTestClient();

        try
        {
            var getAllResponse = await client.GetAsync("/api/order/");
            Assert.Equal(HttpStatusCode.OK, getAllResponse.StatusCode);
            var allOrders = await getAllResponse.Content.ReadFromJsonAsync<List<OrderData>>();

            Assert.NotNull(allOrders);
            Assert.Equal(id, Assert.Single(allOrders).Id);
            var getResponse = await client.GetAsync($"/api/order/{id}");
            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
            Assert.Equal(id, (await getResponse.Content.ReadFromJsonAsync<OrderData>())!.Id);

            var createResponse = await client.PostAsJsonAsync("/api/order/", new CreateOrderBody(
                [new CreateOrderItem(Guid.NewGuid(), 3.50m, 2)], "Customer", "customer@example.com", "Pickup", DateTime.Now.AddHours(1), ""));
            Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
            Assert.Equal("Customer", create.Received!.CustomerName);

            var updateResponse = await client.PutAsJsonAsync($"/api/order/{id}", new UpdateOrderBody(null, "Updated", null, null, null, null));
            Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);
            Assert.Equal(id, update.Received!.Id);
            Assert.Equal("Updated", update.Received.CustomerName);

            var deleteResponse = await client.DeleteAsync($"/api/order/{id}");
            Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
            Assert.Equal(id, delete.Received!.Id);
        }
        finally
        {
            client.Dispose();
            await app.DisposeAsync();
        }
    }
}
