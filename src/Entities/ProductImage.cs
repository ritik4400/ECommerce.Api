// Entities/ProductImage.cs
namespace ECommerce.Api.Entities;

public class ProductImage : BaseEntity
{
    public Guid ProductId { get; set; }
    public string Url { get; set; } = null!;
    public int DisplayOrder { get; set; }

    public Product Product { get; set; } = null!;
}