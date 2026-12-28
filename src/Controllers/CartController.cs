// Controllers/CartController.cs
using ECommerce.Api.DTOs;
using ECommerce.Api.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController, Authorize]
[Route("api/cart")]
public class CartController(ICartService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken ct) =>
        Ok(await service.GetAsync(User.GetUserId(), ct));

    [HttpPost("items")]
    public async Task<IActionResult> AddItem(AddCartItemRequest request, CancellationToken ct) =>
        Ok(await service.AddItemAsync(User.GetUserId(), request, ct));

    [HttpPut("items/{productId:guid}")]
    public async Task<IActionResult> UpdateItem(
        Guid productId, UpdateCartItemRequest request, CancellationToken ct) =>
        Ok(await service.UpdateItemAsync(User.GetUserId(), productId, request.Quantity, ct));

    [HttpDelete("items/{productId:guid}")]
    public async Task<IActionResult> RemoveItem(Guid productId, CancellationToken ct) =>
        Ok(await service.RemoveItemAsync(User.GetUserId(), productId, ct));

    [HttpDelete]
    public async Task<IActionResult> Clear(CancellationToken ct)
    {
        await service.ClearAsync(User.GetUserId(), ct);
        return NoContent();
    }
    [HttpGet("quote")]
    public async Task<IActionResult> Quote(CancellationToken ct) =>
    Ok(await service.GetQuoteAsync(User.GetUserId(), ct));
}