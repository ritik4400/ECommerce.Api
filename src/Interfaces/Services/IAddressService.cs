// Interfaces/Services/IAddressService.cs
using ECommerce.Api.DTOs;

namespace ECommerce.Api.Interfaces.Services;

public interface IAddressService
{
    Task<IReadOnlyList<AddressResponse>> GetAllAsync(Guid userId, CancellationToken ct);
    Task<AddressResponse> CreateAsync(Guid userId, AddressRequest request, CancellationToken ct);
    Task<AddressResponse> UpdateAsync(Guid userId, Guid id, AddressRequest request, CancellationToken ct);
    Task DeleteAsync(Guid userId, Guid id, CancellationToken ct);
}