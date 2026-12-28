// Controllers/AddressesController.cs
using ECommerce.Api.DTOs;
using ECommerce.Api.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController, Authorize]
[Route("api/addresses")]
public class AddressesController(IAddressService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct) =>
        Ok(await service.GetAllAsync(User.GetUserId(), ct));

    [HttpPost]
    public async Task<IActionResult> Create(AddressRequest request, CancellationToken ct) =>
        StatusCode(StatusCodes.Status201Created,
            await service.CreateAsync(User.GetUserId(), request, ct));

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, AddressRequest request, CancellationToken ct) =>
        Ok(await service.UpdateAsync(User.GetUserId(), id, request, ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await service.DeleteAsync(User.GetUserId(), id, ct);
        return NoContent();
    }
}