// Entities/CartItem.cs
namespace ECommerce.Api.Entities;

public class CartItem : BaseEntity
{
    public Guid CartId { get; set; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }   // price is read live from Product

    public Cart Cart { get; set; } = null!;
    public Product Product { get; set; } = null!;
}