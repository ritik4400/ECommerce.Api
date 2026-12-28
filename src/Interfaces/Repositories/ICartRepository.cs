// Interfaces/Repositories/ICartRepository.cs
using ECommerce.Api.Entities;

namespace ECommerce.Api.Interfaces.Repositories;

public interface ICartRepository
{
    Task<Cart?> GetByUserIdAsync(Guid userId, CancellationToken ct);
    void Add(Cart cart);
}