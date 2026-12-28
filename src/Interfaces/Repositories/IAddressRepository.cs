// Interfaces/Repositories/IAddressRepository.cs
using ECommerce.Api.Entities;

namespace ECommerce.Api.Interfaces.Repositories;

public interface IAddressRepository
{
    Task<List<Address>> GetByUserAsync(Guid userId, CancellationToken ct);
    Task<Address?> GetAsync(Guid userId, Guid id, CancellationToken ct);
    Task ClearDefaultAsync(Guid userId, Guid exceptId, CancellationToken ct);
    void Add(Address address);
    void Remove(Address address);
}