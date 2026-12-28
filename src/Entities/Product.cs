// Entities/Product.cs
namespace ECommerce.Api.Entities;

public class Product : BaseEntity
{
    public Guid CategoryId { get; set; }
    public string Name { get; set; } = null!;
    public string Slug { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public bool IsActive { get; set; } = true;
    public uint Version { get; set; }   // concurrency token

    public Category Category { get; set; } = null!;
    public ICollection<ProductImage> Images { get; set; } = [];
}