// Entities/Order.cs
using ECommerce.Api.Entities.Enums;

namespace ECommerce.Api.Entities;

public class Order : BaseEntity
{
    public Guid UserId { get; set; }
    public string OrderNumber { get; set; } = null!;
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public decimal SubTotal { get; set; }
    public decimal ShippingFee { get; set; }
    public decimal TotalAmount { get; set; }
    public ShippingAddress ShippingAddress { get; set; } = null!;
    public uint Version { get; set; }   // stops conflicting status updates

    public User User { get; set; } = null!;
    public Payment Payment { get; set; } = null!;
    public ICollection<OrderItem> Items { get; set; } = [];
    public ICollection<OrderStatusHistory> StatusHistory { get; set; } = [];
}