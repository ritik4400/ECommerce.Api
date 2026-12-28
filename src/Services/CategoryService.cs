// Services/CategoryService.cs
using ECommerce.Api.DTOs;
using ECommerce.Api.Entities;
using ECommerce.Api.Exceptions;
using ECommerce.Api.Interfaces.Repositories;
using ECommerce.Api.Interfaces.Services;

namespace ECommerce.Api.Services;

public class CategoryService(ICategoryRepository categories, IUnitOfWork unitOfWork) : ICategoryService
{
    public async Task<IReadOnlyList<CategoryResponse>> GetAllAsync(bool includeInactive, CancellationToken ct) =>
        (await categories.GetAllAsync(includeInactive, ct)).Select(ToResponse).ToList();

    public async Task<CategoryResponse> CreateAsync(CategoryRequest request, CancellationToken ct)
    {
        var slug = SlugGenerator.Generate(request.Name, 120);
        if (slug.Length == 0) throw new BadRequestException("Name must contain letters or digits.");
        if (await categories.SlugExistsAsync(slug, ct)) throw new ConflictException("Category already exists.");
        await ValidateParentAsync(request.ParentCategoryId, ct);

        var category = new Category
        {
            Name = request.Name.Trim(),
            Slug = slug,
            ParentCategoryId = request.ParentCategoryId,
            IsActive = request.IsActive
        };

        categories.Add(category);
        await unitOfWork.SaveChangesAsync(ct);
        return ToResponse(category);
    }

    public async Task<CategoryResponse> UpdateAsync(Guid id, CategoryRequest request, CancellationToken ct)
    {
        var category = await FindAsync(id, ct);

        if (request.ParentCategoryId is not null)
        {
            if (request.ParentCategoryId == id || await categories.HasChildrenAsync(id, ct))
                throw new BadRequestException("Categories can only be two levels deep.");
            await ValidateParentAsync(request.ParentCategoryId, ct);
        }

        if (!request.IsActive) await EnsureCanDeactivateAsync(id, ct);

        category.Name = request.Name.Trim();
        category.ParentCategoryId = request.ParentCategoryId;
        category.IsActive = request.IsActive;

        await unitOfWork.SaveChangesAsync(ct);
        return ToResponse(category);
    }

    public async Task DeactivateAsync(Guid id, CancellationToken ct)
    {
        var category = await FindAsync(id, ct);
        await EnsureCanDeactivateAsync(id, ct);
        category.IsActive = false;
        await unitOfWork.SaveChangesAsync(ct);
    }

    private async Task<Category> FindAsync(Guid id, CancellationToken ct) =>
        await categories.GetByIdAsync(id, ct) ?? throw new NotFoundException("Category not found.");

    private async Task ValidateParentAsync(Guid? parentId, CancellationToken ct)
    {
        if (parentId is not { } id) return;
        var parent = await FindAsync(id, ct);
        if (!parent.IsActive || parent.ParentCategoryId is not null)
            throw new BadRequestException("Parent must be an active top-level category.");
    }

    private async Task EnsureCanDeactivateAsync(Guid id, CancellationToken ct)
    {
        if (await categories.HasActiveDependentsAsync(id, ct))
            throw new ConflictException("Category still has active products or subcategories.");
    }

    private static CategoryResponse ToResponse(Category c) =>
        new(c.Id, c.Name, c.Slug, c.ParentCategoryId, c.IsActive);
}