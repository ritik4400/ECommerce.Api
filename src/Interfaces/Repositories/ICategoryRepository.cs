// Interfaces/Repositories/ICategoryRepository.cs
using ECommerce.Api.Entities;

namespace ECommerce.Api.Interfaces.Repositories;

public interface ICategoryRepository
{
    Task<List<Category>> GetAllAsync(bool includeInactive, CancellationToken ct);
    Task<Category?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<bool> SlugExistsAsync(string slug, CancellationToken ct);
    Task<bool> HasChildrenAsync(Guid id, CancellationToken ct);
    Task<bool> HasActiveDependentsAsync(Guid id, CancellationToken ct);
    void Add(Category category);
}