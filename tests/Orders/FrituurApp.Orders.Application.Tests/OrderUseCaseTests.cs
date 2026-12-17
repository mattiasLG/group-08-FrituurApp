using Aornis;
using FrituurApp.Orders.Application.Contracts.Data;
using FrituurApp.Orders.Application.Contracts.Ports;
using FrituurApp.Orders.Application.Orders;
using FrituurApp.Orders.Domain.Orders;
using FrituurApp.Orders.Domain.Orders.ValueObjects;
using FrituurApp.Orders.Domain.Orders.DomainExceptions;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Domain;
using FrituurApp.Shared.Exceptions;
using Microsoft.Extensions.Logging.Abstractions;

namespace FrituurApp.Orders.Application.Tests;

public sealed class OrderUseCaseTests
{
    private sealed class FakeOrderRepository : IOrderRepository
    {
        public Dictionary<OrderId, Order> Orders { get; } = [];
        public bool RemoveCalled { get; private set; }
        public Task<bool> Exists(OrderId id) => Task.FromResult(Orders.ContainsKey(id));
        public Task<Optional<Order>> ById(OrderId id) => Task.FromResult(Orders.TryGetValue(id, out var order) ? Optional.Of(order) : Optional<Order>.Empty);
        public Task Save(Order order) { Orders[order.Id] = order; return Task.CompletedTask; }
        public Task Remove(Order order) { RemoveCalled = true; Orders.Remove(order.Id); return Task.CompletedTask; }
    }

    private sealed class FakeUnitOfWork : IOrdersUnitOfWork
    {
        public FakeOrderRepository Repository { get; } = new();
        public IAggregateRoot? SavedAggregate { get; private set; }
        public bool DoCalled { get; private set; }
        public Task Save<TRepository>(IAggregateRoot aggregateRoot) where TRepository : IRepository { SavedAggregate = aggregateRoot; return Task.CompletedTask; }
        public Task Do() { DoCalled = true; return Task.CompletedTask; }
        public TRepository Repo<TRepository>() where TRepository : IRepository => (TRepository)(object)Repository;
    }

    private sealed class FakeGetAllOrders(IReadOnlyList<OrderData> result) : IGetAllOrders
    {
        public int Calls { get; private set; }
        public Task<IReadOnlyList<OrderData>> Fetch() { Calls++; return Task.FromResult(result); }
    }

    private sealed class FakeGetOrderById(OrderData result) : IGetOrderById
    {
        public Guid? RequestedId { get; private set; }
        public Task<OrderData> Fetch(Guid orderId) { RequestedId = orderId; return Task.FromResult(result); }
    }

    private static Order CreateOrder() => Order.Create(
        [FrituurApp.Orders.Domain.Orders.OrderItem.Create(Guid.NewGuid(), FrituurApp.Shared.Domain.ValueObjects.Price.Create(3m), 2)],
        CustomerInformation.Create("Test Customer", "test@example.com"),
        OrderDetails.Create(OrderType.Pickup, DateTime.Now.AddHours(1), ""));

    private static CreateOrderInput ValidCreateInput() => new(
        [new CreateOrderItemInput(Guid.NewGuid(), 3m, 2)], "Test Customer", "test@example.com", "Pickup", DateTime.Now.AddHours(1), "");

    [Fact]
    public async Task CreateOrder_ValidInput_SavesAggregateAndCommits()
    {
        var uow = new FakeUnitOfWork();
        var sut = new CreateOrder(uow, NullLogger<CreateOrder>.Instance);
        var id = await sut.Execute(ValidCreateInput());
        var saved = Assert.IsType<Order>(uow.SavedAggregate);
        Assert.Equal(id, saved.Id.Value);
        Assert.Equal(6m, saved.TotalCost.Amount);
        Assert.True(uow.DoCalled);
    }

    [Fact]
    public async Task CreateOrder_InvalidEmail_DoesNotSaveOrCommit()
    {
        var uow = new FakeUnitOfWork();
        var sut = new CreateOrder(uow, NullLogger<CreateOrder>.Instance);
        await Assert.ThrowsAnyAsync<Exception>(() => sut.Execute(ValidCreateInput() with { CustomerEmail = "invalid" }));
        Assert.Null(uow.SavedAggregate);
        Assert.False(uow.DoCalled);
    }

    [Fact]
    public async Task CreateOrder_EmptyItems_IsRejected()
    {
        var uow = new FakeUnitOfWork();
        var sut = new CreateOrder(uow, NullLogger<CreateOrder>.Instance);
        await Assert.ThrowsAsync<InvalidOrderItemListException>(() => sut.Execute(ValidCreateInput() with { Items = [] }));
        Assert.Null(uow.SavedAggregate);
        Assert.False(uow.DoCalled);
    }

    [Fact]
    public async Task DeleteOrder_ExistingOrder_RemovesAndCommits()
    {
        var uow = new FakeUnitOfWork();
        var order = CreateOrder();
        uow.Repository.Orders.Add(order.Id, order);
        var sut = new DeleteOrder(uow, NullLogger<DeleteOrder>.Instance);
        await ((IUseCase<DeleteOrderInput>)sut).Execute(new DeleteOrderInput(order.Id.Value));
        Assert.True(uow.Repository.RemoveCalled);
        Assert.Empty(uow.Repository.Orders);
        Assert.True(uow.DoCalled);
    }

    [Fact]
    public async Task DeleteOrder_UnknownOrder_ThrowsNotFoundAndDoesNotCommit()
    {
        var uow = new FakeUnitOfWork();
        var sut = new DeleteOrder(uow, NullLogger<DeleteOrder>.Instance);
        await Assert.ThrowsAsync<NotFoundException>(() => ((IUseCase<DeleteOrderInput>)sut).Execute(new DeleteOrderInput(Guid.NewGuid())));
        Assert.False(uow.Repository.RemoveCalled);
        Assert.False(uow.DoCalled);
    }

    [Fact]
    public async Task UpdateOrder_UpdatesCustomerAndCommits()
    {
        var uow = new FakeUnitOfWork();
        var order = CreateOrder();
        uow.Repository.Orders.Add(order.Id, order);
        var sut = new UpdateOrder(uow, NullLogger<UpdateOrder>.Instance);
        var id = await sut.Execute(new UpdateOrderInput(order.Id.Value, CustomerName: "Updated Name"));
        Assert.Equal(order.Id.Value, id);
        Assert.Equal("Updated Name", order.Customer.Name);
        Assert.True(uow.DoCalled);
    }

    [Fact]
    public async Task UpdateOrder_UnknownOrder_ThrowsNotFound()
    {
        var uow = new FakeUnitOfWork();
        var sut = new UpdateOrder(uow, NullLogger<UpdateOrder>.Instance);
        await Assert.ThrowsAsync<NotFoundException>(() => sut.Execute(new UpdateOrderInput(Guid.NewGuid(), CustomerName: "Updated")));
        Assert.False(uow.DoCalled);
    }

    [Fact]
    public async Task UpdateOrder_ReplacesItemsAndRecalculatesTotal()
    {
        var uow = new FakeUnitOfWork();
        var order = CreateOrder();
        uow.Repository.Orders.Add(order.Id, order);
        var sut = new UpdateOrder(uow, NullLogger<UpdateOrder>.Instance);
        await sut.Execute(new UpdateOrderInput(order.Id.Value, Items: [new UpdateOrderItemInput(Guid.NewGuid(), 4m, 3)]));
        Assert.Equal(12m, order.TotalCost.Amount);
        Assert.Equal(3, Assert.Single(order.Items).Quantity);
    }

    [Fact]
    public async Task UpdateOrderStatus_ValidTransition_ChangesStatusAndCommits()
    {
        var uow = new FakeUnitOfWork();
        var order = CreateOrder();
        uow.Repository.Orders.Add(order.Id, order);
        var sut = new UpdateOrderStatus(uow, NullLogger<UpdateOrderStatus>.Instance);
        await ((IUseCase<UpdateOrderStatusInput>)sut).Execute(new UpdateOrderStatusInput(order.Id.Value, "Preparing"));
        Assert.Equal(OrderStatusState.Preparing, order.Status.State);
        Assert.True(uow.DoCalled);
    }

    [Fact]
    public async Task UpdateOrderStatus_InvalidTransition_DoesNotCommit()
    {
        var uow = new FakeUnitOfWork();
        var order = CreateOrder();
        uow.Repository.Orders.Add(order.Id, order);
        var sut = new UpdateOrderStatus(uow, NullLogger<UpdateOrderStatus>.Instance);
        await Assert.ThrowsAsync<InvalidOrderStatusTransitionException>(() => ((IUseCase<UpdateOrderStatusInput>)sut).Execute(new UpdateOrderStatusInput(order.Id.Value, "Done")));
        Assert.False(uow.DoCalled);
    }

    [Fact]
    public async Task UpdateOrderStatus_UnknownOrder_ThrowsNotFound()
    {
        var uow = new FakeUnitOfWork();
        var sut = new UpdateOrderStatus(uow, NullLogger<UpdateOrderStatus>.Instance);
        await Assert.ThrowsAsync<NotFoundException>(() => ((IUseCase<UpdateOrderStatusInput>)sut).Execute(new UpdateOrderStatusInput(Guid.NewGuid(), "Preparing")));
    }

    [Fact]
    public async Task GetAllOrders_DelegatesToQueryPort()
    {
        IReadOnlyList<OrderData> expected = [new(Guid.NewGuid(), [], 0m, new("Customer", "c@example.com"), new("Pickup", DateTime.Now.AddHours(1), ""), "Pending")];
        var query = new FakeGetAllOrders(expected);
        var result = await new GetAllOrders(query).Execute(new GetAllOrdersInput());
        Assert.Same(expected, result);
        Assert.Equal(1, query.Calls);
    }

    [Fact]
    public async Task GetOrderById_DelegatesRequestedIdToQueryPort()
    {
        var id = Guid.NewGuid();
        var expected = new OrderData(id, [], 0m, new("Customer", "c@example.com"), new("Pickup", DateTime.Now.AddHours(1), ""), "Pending");
        var query = new FakeGetOrderById(expected);
        var result = await new GetOrderById(query).Execute(new GetOrderByIdInput(id));
        Assert.Same(expected, result);
        Assert.Equal(id, query.RequestedId);
    }
}
