// Controllers/AdminUsersController.cs
using ECommerce.Api.DTOs;
using ECommerce.Api.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController, Authorize(Roles = "Admin")]
[Route("api/admin/users")]
public class AdminUsersController(IUserService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] UserQuery query, CancellationToken ct) =>
        Ok(await service.SearchAsync(query, ct));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct) =>
        Ok(await service.GetByIdAsync(id, ct));

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> SetStatus(Guid id, UpdateUserStatusRequest request, CancellationToken ct) =>
        Ok(await service.SetActiveAsync(User.GetUserId(), id, request.IsActive!.Value, ct));

    [HttpPatch("{id:guid}/role")]
    public async Task<IActionResult> SetRole(Guid id, UpdateUserRoleRequest request, CancellationToken ct) =>
        Ok(await service.SetRoleAsync(User.GetUserId(), id, request.Role!.Value, ct));
}