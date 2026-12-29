// Controllers/AdminOrdersController.cs
using ECommerce.Api.DTOs;
using ECommerce.Api.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController, Authorize(Roles = "Admin")]
[Route("api/admin/orders")]
public class AdminOrdersController(IOrderService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] OrderQuery query, CancellationToken ct) =>
        Ok(await service.SearchAsync(null, query, ct));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct) =>
        Ok(await service.GetByIdAsync(id, null, ct));

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(
        Guid id, UpdateOrderStatusRequest request, CancellationToken ct) =>
        Ok(await service.UpdateStatusAsync(
            User.GetUserId(), id, request.Status!.Value, request.Note, ct));
}