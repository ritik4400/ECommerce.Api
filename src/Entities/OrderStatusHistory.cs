// Entities/OrderStatusHistory.cs
using ECommerce.Api.Entities.Enums;

namespace ECommerce.Api.Entities;

public class OrderStatusHistory : BaseEntity
{
    public Guid OrderId { get; set; }
    public OrderStatus Status { get; set; }
    public string? Note { get; set; }
    public Guid ChangedByUserId { get; set; }

    public Order Order { get; set; } = null!;
    public User ChangedByUser { get; set; } = null!;
}