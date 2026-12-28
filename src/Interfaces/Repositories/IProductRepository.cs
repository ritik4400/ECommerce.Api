// Interfaces/Repositories/IProductRepository.cs
using ECommerce.Api.DTOs;
using ECommerce.Api.Entities;

namespace ECommerce.Api.Interfaces.Repositories;

public interface IProductRepository
{
    Task<(List<Product> Items, int Total)> SearchAsync(ProductQuery query, bool includeInactive, CancellationToken ct);
    Task<Product?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<Product?> GetBySlugAsync(string slug, CancellationToken ct);
    Task<bool> SkuExistsAsync(string sku, CancellationToken ct);
    void Add(Product product);
}