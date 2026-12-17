using FrituurApp.Orders.Domain.Orders;
using FrituurApp.Orders.Domain.Orders.DomainExceptions;
using FrituurApp.Orders.Domain.Orders.Events;
using FrituurApp.Orders.Domain.Orders.ValueObjects;
using FrituurApp.Shared.Domain.ValueObjects;

namespace FrituurApp.Orders.Domain.Tests;

public sealed class OrderDomainTests
{
    private static CustomerInformation Customer() => CustomerInformation.Create("  Test Customer  ", "test@example.com");
    private static OrderDetails Pickup() => OrderDetails.Create(OrderType.Pickup, DateTime.Now.AddHours(1), "");
    private static OrderItem Item(decimal price = 3.50m, int quantity = 2) => OrderItem.Create(Guid.NewGuid(), Price.Create(price), quantity);
    private static Order CreateOrder(params OrderItem[] items) => Order.Create(items.ToList(), Customer(), Pickup());

    [Fact]
    public void Create_ValidOrder_GeneratesIdAndStartsPending()
    {
        var order = CreateOrder(Item());
        Assert.NotEqual(Guid.Empty, order.Id.Value);
        Assert.Equal(OrderStatusState.Pending, order.Status.State);
    }

    [Fact]
    public void Create_ValidOrder_RaisesOrderCreatedEventWithOrderData()
    {
        var item = Item();
        var order = CreateOrder(item);
        var created = Assert.IsType<OrderCreatedEvent>(Assert.Single(order.DomainEvents));
        Assert.Equal(order.Id, created.OrderId);
        Assert.Single(created.Items);
        Assert.Equal(order.Customer, created.Customer);
        Assert.Equal(order.Details, created.Details);
    }

    [Fact]
    public void Create_CalculatesTotalFromEveryLineTotal()
    {
        var order = CreateOrder(Item(3.50m, 2), Item(2.25m, 3));
        Assert.Equal(13.75m, order.TotalCost.Amount);
    }

    [Fact]
    public void Create_CopiesSuppliedItemsCollection()
    {
        var items = new List<OrderItem> { Item() };
        var order = Order.Create(items, Customer(), Pickup());

        items.Add(Item());

        Assert.Equal(2, order.Items.Count);
    }

    [Fact]
    public void Create_NullItems_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => Order.Create(null!, Customer(), Pickup()));
    }

    [Fact]
    public void Create_NullCustomer_Throws()
    {
        Assert.Throws<InvalidOrderCustomerException>(
            () => Order.Create([Item()], null!, Pickup()));
    }

    [Fact]
    public void Create_NullDetails_Throws()
    {
        Assert.Throws<InvalidOrderDetailsException>(
            () => Order.Create([Item()], Customer(), null!));
    }

    [Fact]
    public void Create_EmptyItems_Throws()
    {
        Assert.Throws<InvalidOrderItemListException>(
            () => Order.Create([], Customer(), Pickup()));
    }

    [Fact]
    public void Create_ItemsContainingNull_Throws()
    {
        Assert.Throws<InvalidOrderItemListException>(
        () => Order.Create([null!], Customer(), Pickup()));
    }

    [Fact]
    public void OrderItem_Create_PreservesInventoryIdPriceAndQuantity()
    {
        var inventoryId = Guid.NewGuid();
        var item = OrderItem.Create(inventoryId, Price.Create(4.25m), 3);
        Assert.NotEqual(Guid.Empty, item.Id.Value);
        Assert.Equal(inventoryId, item.InventoryItemId);
        Assert.Equal(4.25m, item.Price.Amount);
        Assert.Equal(3, item.Quantity);
        Assert.Equal(12.75m, item.LineTotal.Amount);
    }

    [Fact]
    public void OrderItem_Create_NegativeQuantity_ThrowsDomainException()
    {
        Assert.Throws<InvalidOrderItemQuantityException>(() => OrderItem.Create(Guid.NewGuid(), Price.Create(1m), -1));
    }

    [Fact]
    public void CustomerInformation_Create_TrimsNameAndEmail()
    {
        var customer = CustomerInformation.Create("  Test Customer  ", " test@example.com ");
        Assert.Equal("Test Customer", customer.Name);
        Assert.Equal("test@example.com", customer.Email);
    }

    [Fact]
    public void CustomerInformation_Create_EmptyName_Throws()
    {
        Assert.Throws<CustomerInformationNameIsEmpty>(() => CustomerInformation.Create("  ", "test@example.com"));
    }

    [Fact]
    public void CustomerInformation_Create_InvalidEmail_Throws()
    {
        Assert.ThrowsAny<Exception>(() => CustomerInformation.Create("Test", "not-an-email"));
    }

    [Theory]
    [InlineData("Pickup", OrderType.Pickup)]
    [InlineData("Delivery", OrderType.Delivery)]
    public void OrderDetails_Create_StringType_ParsesSupportedValues(string type, OrderType expected)
    {
        var details = OrderDetails.Create(type, DateTime.Now.AddHours(1), expected == OrderType.Delivery ? "Main Street 1" : "");
        Assert.Equal(expected, details.Type);
    }

    [Fact]
    public void OrderDetails_Create_UnknownStringType_Throws()
    {
        Assert.Throws<InvalidOrderTypeException>(() => OrderDetails.Create("DineIn", DateTime.Now.AddHours(1), ""));
    }

    [Fact]
    public void OrderDetails_Create_InvalidEnumValue_Throws()
    {
        Assert.Throws<InvalidOrderTypeException>(() => OrderDetails.Create((OrderType)999, DateTime.Now.AddHours(1), ""));
    }

    [Fact]
    public void OrderDetails_Create_PastPickupTime_Throws()
    {
        Assert.Throws<InvalidRequestedPickupTimeException>(() => OrderDetails.Create(OrderType.Pickup, DateTime.Now.AddMinutes(-1), ""));
    }

    [Fact]
    public void OrderDetails_Create_DeliveryWithoutAddress_Throws()
    {
        Assert.Throws<DeliveryAddressIsEmptyException>(() => OrderDetails.Create(OrderType.Delivery, DateTime.Now.AddHours(1), " "));
    }

    [Fact]
    public void OrderDetails_Create_PickupDoesNotRequireDeliveryAddress()
    {
        var details = OrderDetails.Create(OrderType.Pickup, DateTime.Now.AddHours(1), "");
        Assert.Equal("", details.DeliveryAddress);
    }

    [Fact]
    public void OrderStatus_New_ParsesAllKnownStates()
    {
        Assert.Equal(OrderStatusState.Pending, OrderStatus.New("Pending").State);
        Assert.Equal(OrderStatusState.Preparing, OrderStatus.New("Preparing").State);
        Assert.Equal(OrderStatusState.Done, OrderStatus.New("Done").State);
        Assert.Equal(OrderStatusState.Cancelled, OrderStatus.New("Cancelled").State);
    }

    [Fact]
    public void OrderStatus_New_UnknownState_Throws()
    {
        Assert.Throws<InvalidOrderStatusException>(() => OrderStatus.New("Unknown"));
    }

    [Fact]
    public void Transition_PendingToPreparing_IsAllowed()
    {
        var order = CreateOrder(Item());
        order.TransitionOrderStatus(OrderStatus.Preparing());
        Assert.Equal(OrderStatusState.Preparing, order.Status.State);
    }

    [Fact]
    public void Transition_PendingToDone_IsRejected()
    {
        var order = CreateOrder(Item());
        Assert.Throws<InvalidOrderStatusTransitionException>(() => order.TransitionOrderStatus(OrderStatus.Done()));
    }

    [Fact]
    public void Transition_PendingToCancelled_IsRejectedByCurrentRules()
    {
        var order = CreateOrder(Item());
        Assert.Throws<InvalidOrderStatusTransitionException>(() => order.TransitionOrderStatus(OrderStatus.Cancelled()));
    }

    [Fact]
    public void Transition_PreparingToDone_IsAllowed()
    {
        var order = CreateOrder(Item());
        order.TransitionOrderStatus(OrderStatus.Preparing());
        order.TransitionOrderStatus(OrderStatus.Done());
        Assert.Equal(OrderStatusState.Done, order.Status.State);
    }

    [Fact]
    public void Transition_PreparingToCancelled_IsAllowedByCurrentRules()
    {
        var order = CreateOrder(Item());
        order.TransitionOrderStatus(OrderStatus.Preparing());
        order.TransitionOrderStatus(OrderStatus.Cancelled());
        Assert.Equal(OrderStatusState.Cancelled, order.Status.State);
    }

    [Fact]
    public void Transition_DoneCannotTransitionAgain()
    {
        var order = CreateOrder(Item());
        order.TransitionOrderStatus(OrderStatus.Preparing());
        order.TransitionOrderStatus(OrderStatus.Done());
        Assert.Throws<InvalidOrderStatusTransitionException>(() => order.TransitionOrderStatus(OrderStatus.Cancelled()));
    }

    [Fact]
    public void Transition_CannotTransitionToSameStatus()
    {
        var order = CreateOrder(Item());
        Assert.Throws<InvalidOrderStatusTransitionException>(() => order.TransitionOrderStatus(OrderStatus.Pending()));
    }

    [Fact]
    public void CompleteOrder_WhenPreparing_MarksDoneAndRaisesPaymentRequestedEvent()
    {
        var order = CreateOrder(Item(2.75m, 2));
        order.TransitionOrderStatus(OrderStatus.Preparing());
        order.CompleteOrder();
        Assert.Equal(OrderStatusState.Done, order.Status.State);
        var payment = Assert.Single(order.DomainEvents.OfType<PaymentRequestedEvent>());
        Assert.Equal(order.Id, payment.OrderId);
        Assert.Equal(5.50m, payment.TotalAmount);
    }

    [Fact]
    public void CompleteOrder_WhenPending_ThrowsBecauseTransitionIsInvalid()
    {
        var order = CreateOrder(Item());
        Assert.Throws<InvalidOrderStatusTransitionException>(() => order.CompleteOrder());
        Assert.Empty(order.DomainEvents.OfType<PaymentRequestedEvent>());
    }

    [Fact]
    public void Update_ChangesCustomerAndDetailsAndRecalculatesTotal()
    {
        var order = CreateOrder(Item(2m, 2));
        var customer = CustomerInformation.Create("New Customer", "new@example.com");
        var details = OrderDetails.Create(OrderType.Delivery, DateTime.Now.AddHours(2), "Market 10");
        order.Update(null, customer, details);
        Assert.Equal("New Customer", order.Customer.Name);
        Assert.Equal(details, order.Details);
        Assert.Equal(4m, order.TotalCost.Amount);
    }

    [Fact]
    public void Update_Items_ReplacesItemsAndRecalculatesTotal()
    {
        var order = CreateOrder(Item(2m, 2));
        var replacement = Item(4m, 3);
        order.Update([replacement], null, null);
        Assert.Single(order.Items);
        Assert.Equal(12m, order.TotalCost.Amount);
    }

    [Fact]
    public void Update_NullArguments_LeavesExistingValuesUnchanged()
    {
        var order = CreateOrder(Item(2m, 2));
        var originalCustomer = order.Customer;
        var originalDetails = order.Details;
        order.Update(null, null, null);
        Assert.Equal(originalCustomer, order.Customer);
        Assert.Equal(originalDetails, order.Details);
        Assert.Equal(4m, order.TotalCost.Amount);
    }
}
