// Repositories/CategoryRepository.cs
using ECommerce.Api.src.Data;
using ECommerce.Api.Entities;
using ECommerce.Api.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Repositories;

public class CategoryRepository(ApplicationDbContext db) : ICategoryRepository
{
    public Task<List<Category>> GetAllAsync(bool includeInactive, CancellationToken ct) =>
        db.Categories.AsNoTracking()
            .Where(c => includeInactive || c.IsActive)
            .OrderBy(c => c.Name)
            .ToListAsync(ct);

    public Task<Category?> GetByIdAsync(Guid id, CancellationToken ct) =>
        db.Categories.FirstOrDefaultAsync(c => c.Id == id, ct);

    public Task<bool> SlugExistsAsync(string slug, CancellationToken ct) =>
        db.Categories.AnyAsync(c => c.Slug == slug, ct);

    public Task<bool> HasChildrenAsync(Guid id, CancellationToken ct) =>
        db.Categories.AnyAsync(c => c.ParentCategoryId == id, ct);

    public async Task<bool> HasActiveDependentsAsync(Guid id, CancellationToken ct) =>
        await db.Categories.AnyAsync(c => c.ParentCategoryId == id && c.IsActive, ct) ||
        await db.Products.AnyAsync(p => p.CategoryId == id && p.IsActive, ct);

    public void Add(Category category) => db.Categories.Add(category);
}