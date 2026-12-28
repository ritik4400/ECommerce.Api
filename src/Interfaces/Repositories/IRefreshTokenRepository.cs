// Interfaces/Repositories/IRefreshTokenRepository.cs
using ECommerce.Api.Entities;

namespace ECommerce.Api.Interfaces.Repositories;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetByHashAsync(string tokenHash, CancellationToken ct);
    Task<bool> TryRevokeAsync(Guid id, CancellationToken ct);
    Task RevokeAllForUserAsync(Guid userId, CancellationToken ct);
    void Add(RefreshToken token);
}