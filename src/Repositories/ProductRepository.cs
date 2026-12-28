// Repositories/ProductRepository.cs
using ECommerce.Api.src.Data;
using ECommerce.Api.DTOs;
using ECommerce.Api.Entities;
using ECommerce.Api.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;
using ECommerce.Api.Repositories;

namespace ECommerce.Api.Repositories;

public class ProductRepository(ApplicationDbContext db) : IProductRepository
{
    public async Task<(List<Product> Items, int Total)> SearchAsync(
        ProductQuery q, bool includeInactive, CancellationToken ct)
    {
        var query = db.Products.AsNoTracking();

        if (!includeInactive)
            query = query.Where(p => p.IsActive && p.Category.IsActive);

        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            // Treat % and _ typed by the user as normal characters
            var pattern = LikePattern.Contains(q.Search);
            query = query.Where(p =>
                EF.Functions.ILike(p.Name, pattern, @"\") ||
                EF.Functions.ILike(p.Description!, pattern, @"\"));
        }

        if (q.CategoryId is { } categoryId)
            query = query.Where(p => p.CategoryId == categoryId || p.Category.ParentCategoryId == categoryId);
        if (q.MinPrice is { } min) query = query.Where(p => p.Price >= min);
        if (q.MaxPrice is { } max) query = query.Where(p => p.Price <= max);
        if (q.InStock is { } inStock) query = query.Where(p => (p.StockQuantity > 0) == inStock);

        var total = await query.CountAsync(ct);

        var sorted = q.Sort switch
        {
            ProductSort.PriceAsc => query.OrderBy(p => p.Price),
            ProductSort.PriceDesc => query.OrderByDescending(p => p.Price),
            ProductSort.Name => query.OrderBy(p => p.Name),
            _ => query.OrderByDescending(p => p.CreatedAt)
        };

        var items = await sorted.ThenBy(p => p.Id)   // keeps paging stable
            .Skip((q.Page - 1) * q.PageSize)
            .Take(q.PageSize)
            .Include(p => p.Category)
            .Include(p => p.Images)
            .ToListAsync(ct);

        return (items, total);
    }

    public Task<Product?> GetByIdAsync(Guid id, CancellationToken ct) =>
        WithDetails().FirstOrDefaultAsync(p => p.Id == id, ct);

    public Task<Product?> GetBySlugAsync(string slug, CancellationToken ct) =>
        WithDetails().FirstOrDefaultAsync(p => p.Slug == slug, ct);

    public Task<bool> SkuExistsAsync(string sku, CancellationToken ct) =>
        db.Products.AnyAsync(p => p.Sku == sku, ct);

    public void Add(Product product) => db.Products.Add(product);

    private IQueryable<Product> WithDetails() =>
        db.Products.Include(p => p.Category).Include(p => p.Images);
}