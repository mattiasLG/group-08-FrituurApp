using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Orders.Domain.Repositories;
using FrituurApp.Orders.Application.DTOs;
using FrituurApp.Orders.Application.Ports;
using FrituurApp.Orders.Domain.Entities;
using FrituurApp.Orders.Domain.Enums;
using FrituurApp.Orders.Domain.ValueObjects;

namespace FrituurApp.Orders.Application.UseCases.PlaceOrder;

public sealed class PlaceOrderUseCase(
    IOrdersUnitOfWork unitOfWork,
    ICatalogReader catalogReader) : IUseCase<PlaceOrderCommand, OrderCreatedDto>
{
    public async Task<OrderCreatedDto> Execute(
        PlaceOrderCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        ArgumentNullException.ThrowIfNull(command.Items);

        if (command.Items.Count == 0)
            throw new ArgumentException(
                "An order must contain at least one item.");

        var orderItems = new List<OrderItem>();

        foreach (var requestedItem in command.Items)
        {
            var catalogItem = await catalogReader.GetByIdAsync(
                requestedItem.InventoryItemId,
                cancellationToken);

            if (catalogItem is null)
                throw new InvalidOperationException(
                    $"Catalog item '{requestedItem.InventoryItemId}' was not found.");

            var allergens = catalogItem.Allergens
                .Select(name =>
                {
                    if (!Enum.TryParse<Allergen>(
                        name,
                        ignoreCase: true,
                        out var allergen))
                    {
                        throw new InvalidOperationException(
                            $"Unknown allergen: '{name}'.");
                    }

                    return allergen;
                })
                .ToList();

            var orderItem = OrderItem.Create(
                catalogItem.ItemId,
                ToLocalizedText(catalogItem.Name),
                ToLocalizedText(catalogItem.Description),
                ToLocalizedText(catalogItem.Ingredients),
                Money.Create(catalogItem.Price),
                catalogItem.StockQuantity,
                requestedItem.Quantity,
                allergens,
                catalogItem.IsOrderable);

            orderItems.Add(orderItem);
        }

        var customer = CustomerInformation.Create(
            command.CustomerName,
            command.CustomerEmail);

        var details = command.OrderType switch
        {
            OrderType.Pickup =>
                OrderDetails.CreatePickup(command.RequestedPickupTime),

            OrderType.Delivery =>
                OrderDetails.CreateDelivery(
                    command.DeliveryAddress ?? string.Empty),

            _ => throw new ArgumentException("Invalid order type.")
        };

        var order = Order.Create(orderItems, customer, details);

        await unitOfWork.Save<IOrderRepository>(order, cancellationToken);
        await unitOfWork.Do(cancellationToken);

        return new OrderCreatedDto(
            order.Id.Value,
            order.TotalCost.Amount,
            order.Status);
    }

    private static LocalizedText ToLocalizedText(
        IReadOnlyDictionary<string, string> translations)
    {
        var values = new Dictionary<Language, string>();

        foreach (var translation in translations)
        {
            if (!Enum.TryParse<Language>(
                translation.Key,
                ignoreCase: true,
                out var language))
            {
                continue;
            }

            values[language] = translation.Value;
        }

        return LocalizedText.Create(values);
    }
}
