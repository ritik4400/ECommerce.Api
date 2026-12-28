using ECommerce.Api.DTOs;

namespace ECommerce.Api.Interfaces.Services;

public interface IProductService
{
    Task<PagedResult<ProductResponse>> SearchAsync(
        ProductQuery query,
        bool includeInactive,
        CancellationToken ct);

    Task<ProductResponse> GetByIdAsync(Guid id, CancellationToken ct);

    Task<ProductResponse> GetForAdminAsync(Guid id, CancellationToken ct);

    Task<ProductResponse> GetBySlugAsync(string slug, CancellationToken ct);

    Task<ProductResponse> CreateAsync(
        CreateProductRequest request,
        CancellationToken ct);

    Task<ProductResponse> UpdateAsync(
        Guid id,
        UpdateProductRequest request,
        CancellationToken ct);

    Task<ProductResponse> AdjustStockAsync(
        Guid id,
        int change,
        CancellationToken ct);

    Task DeactivateAsync(Guid id, CancellationToken ct);

    Task<ProductResponse> AddImageAsync(
        Guid id,
        AddProductImageRequest request,
        CancellationToken ct);

    Task<ProductResponse> UploadImageAsync(
        Guid id,
        Stream content,
        long length,
        int displayOrder,
        CancellationToken ct);

    Task RemoveImageAsync(
        Guid id,
        Guid imageId,
        CancellationToken ct);
}