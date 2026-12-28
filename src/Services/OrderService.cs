// Services/OrderService.cs
using System.Security.Cryptography;
using ECommerce.Api.DTOs;
using ECommerce.Api.Entities;
using ECommerce.Api.Entities.Enums;
using ECommerce.Api.Exceptions;
using ECommerce.Api.Interfaces.Repositories;
using ECommerce.Api.Interfaces.Services;
using ECommerce.Api.Settings;
using Microsoft.Extensions.Options;

namespace ECommerce.Api.Services;

public class OrderService(
    IOrderRepository orders,
    ICartRepository carts,
    IAddressRepository addresses,
    IUnitOfWork unitOfWork,
    IShippingCalculator shipping) : IOrderService
{
    public async Task<OrderResponse> PlaceAsync(Guid userId, Guid addressId, CancellationToken ct)
    {
        var address = await addresses.GetAsync(userId, addressId, ct)
            ?? throw new NotFoundException("Address not found.");

        var cart = await carts.GetByUserIdAsync(userId, ct);
        if (cart is null || cart.Items.Count == 0)
    throw new ConflictException("Your cart is empty.");

        var order = new Order
        {
            UserId = userId,
            OrderNumber = $"ORD-{DateTime.UtcNow:yyyyMMdd}-{RandomNumberGenerator.GetHexString(8)}",
            ShippingAddress = new ShippingAddress
            {
                FullName = address.FullName,
                PhoneNumber = address.PhoneNumber,
                Line1 = address.Line1,
                Line2 = address.Line2,
                City = address.City,
                State = address.State,
                PostalCode = address.PostalCode,
                Country = address.Country
            }
        };

        foreach (var item in cart.Items)
        {
            var product = item.Product;
            if (!product.IsActive || !product.Category.IsActive)
                throw new ConflictException($"{product.Name} is no longer available.");
            if (product.StockQuantity < item.Quantity)
                throw new ConflictException($"Only {product.StockQuantity} of {product.Name} left.");

            product.StockQuantity -= item.Quantity;
            order.Items.Add(new OrderItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                UnitPrice = product.Price,   // taken from the database, never from the client
                Quantity = item.Quantity
            });
        }

        order.SubTotal = order.Items.Sum(i => i.UnitPrice * i.Quantity);
        order.ShippingFee = shipping.GetFee(order.SubTotal);
        order.TotalAmount = order.SubTotal + order.ShippingFee;
        order.Payment = new Payment { Amount = order.TotalAmount };
        AddHistory(order, userId, "Order placed");

        orders.Add(order);
        cart.Items.Clear();

        await unitOfWork.SaveChangesAsync(ct);   // everything commits together
        return ToResponse(order);
    }

    public async Task<PagedResult<OrderSummaryResponse>> SearchAsync(
        Guid? userId, OrderQuery query, CancellationToken ct)
    {
        var (items, total) = await orders.SearchAsync(userId, query, ct);
        var result = items.Select(o => new OrderSummaryResponse(
            o.Id, o.OrderNumber, o.Status, o.TotalAmount,
            o.Items.Sum(i => i.Quantity), o.CreatedAt)).ToList();

        return new(result, query.Page, query.PageSize, total);
    }

    public async Task<OrderResponse> GetByIdAsync(Guid id, Guid? userId, CancellationToken ct) =>
        ToResponse(await FindAsync(id, userId, ct));

    public async Task<OrderResponse> CancelAsync(Guid userId, Guid id, CancellationToken ct)
    {
        var order = await FindAsync(id, userId, ct);
        if (order.Status is not (OrderStatus.Pending or OrderStatus.Confirmed))
            throw new ConflictException("This order can no longer be cancelled.");

        return await ChangeStatusAsync(order, OrderStatus.Cancelled, userId, "Cancelled by customer", ct);
    }

    public async Task<OrderResponse> UpdateStatusAsync(
        Guid adminId, Guid id, OrderStatus status, string? note, CancellationToken ct)
    {
        var order = await FindAsync(id, null, ct);
        if (!CanMove(order.Status, status))
            throw new ConflictException($"Cannot change status from {order.Status} to {status}.");

        return await ChangeStatusAsync(order, status, adminId, note, ct);
    }

    private async Task<OrderResponse> ChangeStatusAsync(
        Order order, OrderStatus status, Guid changedBy, string? note, CancellationToken ct)
    {
        order.Status = status;

        if (status == OrderStatus.Cancelled)
        {
            foreach (var item in order.Items)
                item.Product.StockQuantity += item.Quantity;
            order.Payment.Status = PaymentStatus.Cancelled;
        }
        else if (status == OrderStatus.Delivered)
        {
            order.Payment.Status = PaymentStatus.Paid;
            order.Payment.PaidAt = DateTime.UtcNow;
        }

        AddHistory(order, changedBy, note);
        await unitOfWork.SaveChangesAsync(ct);
        return ToResponse(order);
    }

    private static bool CanMove(OrderStatus from, OrderStatus to) => (from, to) switch
    {
        (OrderStatus.Pending, OrderStatus.Confirmed or OrderStatus.Cancelled) => true,
        (OrderStatus.Confirmed, OrderStatus.Shipped or OrderStatus.Cancelled) => true,
        (OrderStatus.Shipped, OrderStatus.Delivered or OrderStatus.Cancelled) => true,
        _ => false
    };

    private static void AddHistory(Order order, Guid userId, string? note) =>
        order.StatusHistory.Add(new OrderStatusHistory
        {
            Status = order.Status,
            ChangedByUserId = userId,
            Note = note
        });

    private async Task<Order> FindAsync(Guid id, Guid? userId, CancellationToken ct) =>
        await orders.GetByIdAsync(id, userId, ct) ?? throw new NotFoundException("Order not found.");

    private static OrderResponse ToResponse(Order o)
    {
        var a = o.ShippingAddress;
        return new OrderResponse(
            o.Id, o.OrderNumber, o.Status, o.SubTotal, o.ShippingFee, o.TotalAmount,
            o.Payment.Method, o.Payment.Status,
            new ShippingAddressResponse(
                a.FullName, a.PhoneNumber, a.Line1, a.Line2, a.City, a.State, a.PostalCode, a.Country),
            o.Items.Select(i => new OrderItemResponse(
                i.ProductId, i.ProductName, i.UnitPrice, i.Quantity, i.UnitPrice * i.Quantity)).ToList(),
            o.StatusHistory.OrderBy(h => h.CreatedAt)
                .Select(h => new StatusHistoryResponse(h.Status, h.Note, h.CreatedAt)).ToList(),
            o.CreatedAt);
    }
}