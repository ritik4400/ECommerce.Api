// DTOs/CartDtos.cs
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.DTOs;

public record AddCartItemRequest(Guid ProductId, [Range(1, 10)] int Quantity);

public record UpdateCartItemRequest([Range(1, 10)] int Quantity);

public record CartItemResponse(
    Guid ProductId, string ProductName, string Slug, string? ImageUrl,
    decimal UnitPrice, int Quantity, decimal LineTotal, bool IsAvailable);

public record CartResponse(IReadOnlyList<CartItemResponse> Items, decimal SubTotal);

public record QuoteResponse(
    decimal SubTotal, decimal ShippingFee, decimal TotalAmount, decimal FreeShippingThreshold);