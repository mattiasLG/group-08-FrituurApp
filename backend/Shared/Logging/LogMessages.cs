using Microsoft.Extensions.Logging;

namespace FrituurApp.Shared.Logging;

/// <summary>
/// Centralized logging messages using the LoggerMessage source generator.
/// Event id ranges: 1000-1099 shared infrastructure, 1100 Inventory, 1200 Orders, 1300 Tickets.
/// </summary>
public static partial class LogMessages
{
    // Domain events (1000-1009)
    [LoggerMessage(EventId = 1000, Level = LogLevel.Information,
        Message = "Publishing domain event of type: {EventType}")]
    public static partial void LogPublishingDomainEvent(this ILogger logger, string? eventType);

    [LoggerMessage(EventId = 1001, Level = LogLevel.Information,
        Message = "Registering domain event listener of type: {ListenerType}")]
    public static partial void LogRegisteringDomainEventListener(this ILogger logger, string? listenerType);

    // Web API (1010-1019)
    [LoggerMessage(EventId = 1010, Level = LogLevel.Warning,
        Message = "Client Error: {Title} - {Message}")]
    public static partial void LogClientError(this ILogger logger, string title, string message);

    [LoggerMessage(EventId = 1011, Level = LogLevel.Error,
        Message = "Server Error: {Message}")]
    public static partial void LogServerError(this ILogger logger, Exception exception, string message);

    // Persistence (1020-1029)
    [LoggerMessage(EventId = 1020, Level = LogLevel.Information,
        Message = "Seeding initial data...")]
    public static partial void LogSeedingInitialData(this ILogger logger);

    // Inventory (1100-1199)
    [LoggerMessage(EventId = 1100, Level = LogLevel.Information,
        Message = "Item {ItemId} added to the inventory.")]
    public static partial void LogItemAdded(this ILogger logger, Guid itemId);

    [LoggerMessage(EventId = 1101, Level = LogLevel.Information,
        Message = "Item {ItemId} updated.")]
    public static partial void LogItemUpdated(this ILogger logger, Guid itemId);

    [LoggerMessage(EventId = 1102, Level = LogLevel.Information,
        Message = "Item {ItemId} removed from the inventory.")]
    public static partial void LogItemDeleted(this ILogger logger, Guid itemId);

    [LoggerMessage(EventId = 1103, Level = LogLevel.Information,
        Message = "Stock of item {ItemId} changed to {StockQuantity}.")]
    public static partial void LogItemStockChanged(this ILogger logger, Guid itemId, int stockQuantity);

    // Orders (1200-1299)
    [LoggerMessage(EventId = 1200, Level = LogLevel.Information,
        Message = "Order {OrderId} placed with total {TotalCost}.")]
    public static partial void LogOrderPlaced(this ILogger logger, Guid orderId, decimal totalCost);

    [LoggerMessage(EventId = 1201, Level = LogLevel.Information,
        Message = "Order {OrderId} status changed to {Status}.")]
    public static partial void LogOrderStatusChanged(this ILogger logger, Guid orderId, string status);

    // Tickets (1300-1399)
    [LoggerMessage(EventId = 1300, Level = LogLevel.Information,
        Message = "Ticket {TicketId} created for order {OrderId}.")]
    public static partial void LogTicketCreated(this ILogger logger, Guid ticketId, Guid orderId);

    [LoggerMessage(EventId = 1301, Level = LogLevel.Information,
        Message = "Ticket {TicketId} for order {OrderId} is now {Status} (version {Version}).")]
    public static partial void LogTicketStatusChanged(this ILogger logger, Guid ticketId, Guid orderId, string status, int version);

    [LoggerMessage(EventId = 1302, Level = LogLevel.Information,
        Message = "{Handler} is handling integration event {EventId}.")]
    public static partial void LogHandlingIntegrationEvent(this ILogger logger, string handler, Guid eventId);
}
