// Services/ProductService.cs
using ECommerce.Api.DTOs;
using ECommerce.Api.Entities;
using ECommerce.Api.Exceptions;
using ECommerce.Api.Interfaces.Repositories;
using ECommerce.Api.Interfaces.Services;

namespace ECommerce.Api.Services;

public class ProductService(
    IProductRepository products,
    ICategoryRepository categories,
    IUnitOfWork unitOfWork,
    IImageStorage storage) : IProductService
{
    public async Task<PagedResult<ProductResponse>> SearchAsync(
        ProductQuery query, bool includeInactive, CancellationToken ct)
    {
        if (query.MinPrice > query.MaxPrice)
            throw new BadRequestException("MinPrice cannot be greater than MaxPrice.");

        var (items, total) = await products.SearchAsync(query, includeInactive, ct);
        return new(items.Select(ToResponse).ToList(), query.Page, query.PageSize, total);
    }

    public async Task<ProductResponse> GetByIdAsync(Guid id, CancellationToken ct) =>
        ToPublicResponse(await products.GetByIdAsync(id, ct));

    public async Task<ProductResponse> GetBySlugAsync(string slug, CancellationToken ct) =>
        ToPublicResponse(await products.GetBySlugAsync(slug, ct));

    public async Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken ct)
    {
        var sku = request.Sku.Trim().ToUpperInvariant();
        if (await products.SkuExistsAsync(sku, ct)) throw new ConflictException("SKU already exists.");

        var product = new Product
        {
            Name = request.Name.Trim(),
            Sku = sku,
            Slug = SlugGenerator.Generate($"{request.Name}-{sku}", 220),
            Description = request.Description,
            Price = request.Price,
            StockQuantity = request.StockQuantity,
            Category = await GetActiveCategoryAsync(request.CategoryId, ct)
        };

        products.Add(product);
        await unitOfWork.SaveChangesAsync(ct);
        return ToResponse(product);
    }

    public async Task<ProductResponse> UpdateAsync(Guid id, UpdateProductRequest request, CancellationToken ct)
    {
        var product = await FindAsync(id, ct);

        // An inactive product may stay in an inactive category
        if (request.IsActive || request.CategoryId != product.CategoryId)
            product.Category = await GetActiveCategoryAsync(request.CategoryId, ct);

        product.Name = request.Name.Trim();
        product.Description = request.Description;
        product.Price = request.Price;
        product.IsActive = request.IsActive;

        await unitOfWork.SaveChangesAsync(ct);
        return ToResponse(product);
    }

    public async Task<ProductResponse> AdjustStockAsync(Guid id, int change, CancellationToken ct)
    {
        var product = await FindAsync(id, ct);
        if (product.StockQuantity + change < 0) throw new ConflictException("Stock cannot be negative.");

        product.StockQuantity += change;
        await unitOfWork.SaveChangesAsync(ct);   // Version check catches concurrent changes
        return ToResponse(product);
    }

    public async Task DeactivateAsync(Guid id, CancellationToken ct)
    {
        var product = await FindAsync(id, ct);
        product.IsActive = false;
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<ProductResponse> AddImageAsync(Guid id, AddProductImageRequest request, CancellationToken ct)
    {
        var product = await FindAsync(id, ct);
        product.Images.Add(new ProductImage
        {
            ProductId = id,
            Url = request.Url,
            DisplayOrder = request.DisplayOrder
        });

        await unitOfWork.SaveChangesAsync(ct);
        return ToResponse(product);
    }

    public async Task<ProductResponse> GetForAdminAsync(Guid id, CancellationToken ct) =>
    ToResponse(await FindAsync(id, ct));

public async Task<ProductResponse> UploadImageAsync(
    Guid id, Stream content, long length, int displayOrder, CancellationToken ct)
{
    var product = await FindAsync(id, ct);
    var (extension, contentType) = await ImageValidator.ValidateAsync(content, length, ct);

    var url = await storage.UploadAsync(
        $"products/{id}/{Guid.CreateVersion7()}.{extension}", content, contentType, ct);

    try
    {
        product.Images.Add(new ProductImage { ProductId = id, Url = url, DisplayOrder = displayOrder });
        await unitOfWork.SaveChangesAsync(ct);
    }
    catch
    {
        await storage.DeleteAsync(url, CancellationToken.None);   // don't leave orphan files
        throw;
    }

    return ToResponse(product);
}

public async Task RemoveImageAsync(Guid id, Guid imageId, CancellationToken ct)
{
    var product = await FindAsync(id, ct);
    var image = product.Images.FirstOrDefault(i => i.Id == imageId)
        ?? throw new NotFoundException("Image not found.");

    product.Images.Remove(image);
    await unitOfWork.SaveChangesAsync(ct);
    await storage.DeleteAsync(image.Url, ct);
}

    private async Task<Product> FindAsync(Guid id, CancellationToken ct) =>
        await products.GetByIdAsync(id, ct) ?? throw new NotFoundException("Product not found.");

    private async Task<Category> GetActiveCategoryAsync(Guid id, CancellationToken ct)
    {
        var category = await categories.GetByIdAsync(id, ct);
        return category is { IsActive: true }
            ? category
            : throw new BadRequestException("Category does not exist or is inactive.");
    }

    private static ProductResponse ToPublicResponse(Product? p) =>
        p is { IsActive: true, Category.IsActive: true }
            ? ToResponse(p)
            : throw new NotFoundException("Product not found.");

    private static ProductResponse ToResponse(Product p) => new(
        p.Id, p.Name, p.Slug, p.Sku, p.Description, p.Price, p.StockQuantity, p.IsActive,
        p.CategoryId, p.Category.Name,
        p.Images.OrderBy(i => i.DisplayOrder)
            .Select(i => new ProductImageResponse(i.Id, i.Url, i.DisplayOrder))
            .ToList());
}