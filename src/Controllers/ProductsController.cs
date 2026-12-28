// Controllers/ProductsController.cs
using ECommerce.Api.DTOs;
using ECommerce.Api.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController(IProductService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] ProductQuery query, CancellationToken ct) =>
        Ok(await service.SearchAsync(query, false, ct));

    [HttpGet("admin"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> SearchForAdmin([FromQuery] ProductQuery query, CancellationToken ct) =>
        Ok(await service.SearchAsync(query, true, ct));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct) =>
        Ok(await service.GetByIdAsync(id, ct));

    [HttpGet("slug/{slug}")]
    public async Task<IActionResult> GetBySlug(string slug, CancellationToken ct) =>
        Ok(await service.GetBySlugAsync(slug, ct));

    [HttpPost, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(CreateProductRequest request, CancellationToken ct)
    {
        var product = await service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [HttpPut("{id:guid}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(Guid id, UpdateProductRequest request, CancellationToken ct) =>
        Ok(await service.UpdateAsync(id, request, ct));

    [HttpPatch("{id:guid}/stock"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> AdjustStock(Guid id, AdjustStockRequest request, CancellationToken ct) =>
        Ok(await service.AdjustStockAsync(id, request.QuantityChange, ct));

    [HttpDelete("{id:guid}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken ct)
    {
        await service.DeactivateAsync(id, ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/images"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> AddImage(Guid id, AddProductImageRequest request, CancellationToken ct) =>
        Ok(await service.AddImageAsync(id, request, ct));

    [HttpDelete("{id:guid}/images/{imageId:guid}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> RemoveImage(Guid id, Guid imageId, CancellationToken ct)
    {
        await service.RemoveImageAsync(id, imageId, ct);
        return NoContent();
    }
    [HttpGet("admin/{id:guid}"), Authorize(Roles = "Admin")]
public async Task<IActionResult> GetForAdmin(Guid id, CancellationToken ct) =>
    Ok(await service.GetForAdminAsync(id, ct));

[HttpPost("{id:guid}/images/upload"), Authorize(Roles = "Admin")]
[RequestSizeLimit(6 * 1024 * 1024)]
public async Task<IActionResult> UploadImage(
    Guid id, IFormFile file, [FromForm] int displayOrder, CancellationToken ct)
{
    await using var stream = file.OpenReadStream();
    return Ok(await service.UploadImageAsync(id, stream, file.Length, displayOrder, ct));
}
}