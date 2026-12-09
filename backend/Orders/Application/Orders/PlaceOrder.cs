using FrituurApp.Orders.Application.Contracts.Data;
using FrituurApp.Orders.Application.Contracts.Ports;
using FrituurApp.Orders.Domain.Orders;
using FrituurApp.Orders.Domain.Orders.ValueObjects;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Exceptions;
using FrituurApp.Shared.Logging;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Orders.Application.Orders;

public sealed class PlaceOrder(
    IOrdersUnitOfWork uow,
    ICatalogReader catalogReader,
    ILogger<PlaceOrder> logger
) : IUseCase<PlaceOrderInput, PlaceOrderOutput>
{
    public async Task<PlaceOrderOutput> Execute(PlaceOrderInput input, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input.Items);

        // Load the catalog once instead of once per order line.
        Dictionary<Guid, CatalogItemData> catalog = (await catalogReader.All(cancellationToken))
            .ToDictionary(item => item.ItemId);

        List<OrderItem> orderItems = input.Items
            .Select(line => ToOrderItem(line, catalog))
            .ToList();

        Order order = Order.Create(
            orderItems,
            CustomerInformation.Create(input.CustomerName, input.CustomerEmail),
            ToOrderDetails(input)
        );

        await uow.Save<IOrderRepository>(order, cancellationToken);
        await uow.Do(cancellationToken);

        logger.LogOrderPlaced(order.Id.Value, order.TotalCost.Amount);

        return new PlaceOrderOutput(order.Id.Value, order.TotalCost.Amount, order.Status.ToString());
    }

    private static OrderItem ToOrderItem(PlaceOrderLineInput line, IReadOnlyDictionary<Guid, CatalogItemData> catalog)
    {
        if (!catalog.TryGetValue(line.InventoryItemId, out CatalogItemData? catalogItem))
            throw new NotFoundException($"Catalog item '{line.InventoryItemId}' was not found.");

        return OrderItem.Create(
            catalogItem.ItemId,
            ToLocalizedText(catalogItem.Name),
            ToLocalizedText(catalogItem.Description),
            ToLocalizedText(catalogItem.Ingredients),
            Money.Create(catalogItem.Price),
            catalogItem.StockQuantity,
            line.Quantity,
            catalogItem.Allergens.Select(ToAllergen),
            catalogItem.IsOrderable
        );
    }

    private static OrderDetails ToOrderDetails(PlaceOrderInput input) => input.OrderType switch
    {
        OrderType.Pickup => OrderDetails.CreatePickup(input.RequestedPickupTime),
        OrderType.Delivery => OrderDetails.CreateDelivery(input.DeliveryAddress ?? string.Empty),
        _ => throw new OrderDomainException("Invalid order type.")
    };

    private static Allergen ToAllergen(string name) =>
        Enum.TryParse(name, ignoreCase: true, out Allergen allergen)
            ? allergen
            : throw new OrderDomainException($"Unknown allergen: '{name}'.");

    private static LocalizedText ToLocalizedText(IReadOnlyDictionary<string, string> translations)
    {
        Dictionary<Language, string> values = [];

        foreach ((string key, string value) in translations)
        {
            if (Enum.TryParse(key, ignoreCase: true, out Language language))
                values[language] = value;
        }

        return LocalizedText.Create(values);
    }
}
