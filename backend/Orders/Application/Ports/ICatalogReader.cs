using FrituurApp.Orders.Application.DTOs;

namespace FrituurApp.Orders.Application.Ports;

public interface ICatalogReader
{
    Task<IReadOnlyList<CatalogItemDto>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<CatalogItemDto?> GetByIdAsync(
        Guid itemId,
        CancellationToken cancellationToken = default);
}