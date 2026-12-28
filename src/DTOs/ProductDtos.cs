// DTOs/ProductDtos.cs
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.DTOs;

public record CreateProductRequest(
    Guid CategoryId,
    [Required, StringLength(200)] string Name,
    [Required, StringLength(50)] string Sku,
    [StringLength(4000)] string? Description,
    [Range(0, 10000000)] decimal Price,
    [Range(0, 1000000)] int StockQuantity);

public record UpdateProductRequest(
    Guid CategoryId,
    [Required, StringLength(200)] string Name,
    [StringLength(4000)] string? Description,
    [Range(0, 10000000)] decimal Price,
    bool IsActive);

public record AdjustStockRequest([Range(-100000, 100000)] int QuantityChange);

public record AddProductImageRequest(
    [Required, Url, StringLength(1000)] string Url,
    int DisplayOrder);

public record ProductImageResponse(Guid Id, string Url, int DisplayOrder);

public record ProductResponse(
    Guid Id, string Name, string Slug, string Sku, string? Description,
    decimal Price, int StockQuantity, bool IsActive,
    Guid CategoryId, string CategoryName,
    IReadOnlyList<ProductImageResponse> Images);

public enum ProductSort { Newest, PriceAsc, PriceDesc, Name }

public class ProductQuery
{
    [StringLength(100)] public string? Search { get; set; }
    public Guid? CategoryId { get; set; }
    [Range(0, 10000000)] public decimal? MinPrice { get; set; }
    [Range(0, 10000000)] public decimal? MaxPrice { get; set; }
    public bool? InStock { get; set; }
    public ProductSort Sort { get; set; } = ProductSort.Newest;
    [Range(1, 10000)] public int Page { get; set; } = 1;
    [Range(1, 50)] public int PageSize { get; set; } = 20;
}