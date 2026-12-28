// Interfaces/Services/IOrderService.cs
using ECommerce.Api.DTOs;
using ECommerce.Api.Entities.Enums;

namespace ECommerce.Api.Interfaces.Services;

public interface IOrderService
{
    Task<OrderResponse> PlaceAsync(Guid userId, Guid addressId, CancellationToken ct);
    Task<PagedResult<OrderSummaryResponse>> SearchAsync(Guid? userId, OrderQuery query, CancellationToken ct);
    Task<OrderResponse> GetByIdAsync(Guid id, Guid? userId, CancellationToken ct);
    Task<OrderResponse> CancelAsync(Guid userId, Guid id, CancellationToken ct);
    Task<OrderResponse> UpdateStatusAsync(
        Guid adminId, Guid id, OrderStatus status, string? note, CancellationToken ct);
}