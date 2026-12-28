// Interfaces/Services/ICategoryService.cs
using ECommerce.Api.DTOs;

namespace ECommerce.Api.Interfaces.Services;

public interface ICategoryService
{
    Task<IReadOnlyList<CategoryResponse>> GetAllAsync(bool includeInactive, CancellationToken ct);
    Task<CategoryResponse> CreateAsync(CategoryRequest request, CancellationToken ct);
    Task<CategoryResponse> UpdateAsync(Guid id, CategoryRequest request, CancellationToken ct);
    Task DeactivateAsync(Guid id, CancellationToken ct);
}