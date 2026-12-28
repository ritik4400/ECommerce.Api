// Entities/OrderItem.cs
namespace ECommerce.Api.Entities;

public class OrderItem : BaseEntity
{
    public Guid OrderId { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = null!;   // snapshot
    public decimal UnitPrice { get; set; }             // snapshot
    public int Quantity { get; set; }

    public Order Order { get; set; } = null!;
    public Product Product { get; set; } = null!;
}