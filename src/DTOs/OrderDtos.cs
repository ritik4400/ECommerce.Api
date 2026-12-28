// DTOs/OrderDtos.cs
using System.ComponentModel.DataAnnotations;
using ECommerce.Api.Entities.Enums;

namespace ECommerce.Api.DTOs;

public record PlaceOrderRequest(Guid AddressId);

public record UpdateOrderStatusRequest(
    [Required] OrderStatus? Status,
    [StringLength(500)] string? Note);

public class OrderQuery
{
    public OrderStatus? Status { get; set; }
    [Range(1, 10000)] public int Page { get; set; } = 1;
    [Range(1, 50)] public int PageSize { get; set; } = 20;
}

public record OrderSummaryResponse(
    Guid Id, string OrderNumber, OrderStatus Status,
    decimal TotalAmount, int ItemCount, DateTime CreatedAt);

public record OrderItemResponse(
    Guid ProductId, string ProductName, decimal UnitPrice, int Quantity, decimal LineTotal);

public record ShippingAddressResponse(
    string FullName, string PhoneNumber, string Line1, string? Line2,
    string City, string State, string PostalCode, string Country);

public record StatusHistoryResponse(OrderStatus Status, string? Note, DateTime ChangedAt);

public record OrderResponse(
    Guid Id, string OrderNumber, OrderStatus Status,
    decimal SubTotal, decimal ShippingFee, decimal TotalAmount,
    PaymentMethod PaymentMethod, PaymentStatus PaymentStatus,
    ShippingAddressResponse ShippingAddress,
    IReadOnlyList<OrderItemResponse> Items,
    IReadOnlyList<StatusHistoryResponse> History,
    DateTime CreatedAt);