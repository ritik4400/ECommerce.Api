// Interfaces/Services/ICartService.cs
using ECommerce.Api.DTOs;

namespace ECommerce.Api.Interfaces.Services;

public interface ICartService
{
    Task<CartResponse> GetAsync(Guid userId, CancellationToken ct);
    Task<QuoteResponse> GetQuoteAsync(Guid userId, CancellationToken ct);
    Task<CartResponse> AddItemAsync(Guid userId, AddCartItemRequest request, CancellationToken ct);
    Task<CartResponse> UpdateItemAsync(Guid userId, Guid productId, int quantity, CancellationToken ct);
    Task<CartResponse> RemoveItemAsync(Guid userId, Guid productId, CancellationToken ct);
    Task ClearAsync(Guid userId, CancellationToken ct);
}