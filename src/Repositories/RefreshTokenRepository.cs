// Repositories/RefreshTokenRepository.cs
using ECommerce.Api.src.Data;
using ECommerce.Api.Entities;
using ECommerce.Api.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Repositories;

public class RefreshTokenRepository(ApplicationDbContext db) : IRefreshTokenRepository
{
    public Task<RefreshToken?> GetByHashAsync(string tokenHash, CancellationToken ct) =>
        db.RefreshTokens.Include(t => t.User).FirstOrDefaultAsync(t => t.TokenHash == tokenHash, ct);

    // Atomic: if two requests use the same token, only one gets true
    public async Task<bool> TryRevokeAsync(Guid id, CancellationToken ct) =>
        await Revoke(db.RefreshTokens.Where(t => t.Id == id), ct) == 1;

    public Task RevokeAllForUserAsync(Guid userId, CancellationToken ct) =>
        Revoke(db.RefreshTokens.Where(t => t.UserId == userId), ct);

    public void Add(RefreshToken token) => db.RefreshTokens.Add(token);

    private static Task<int> Revoke(IQueryable<RefreshToken> query, CancellationToken ct) =>
        query.Where(t => t.RevokedAt == null).ExecuteUpdateAsync(s => s
            .SetProperty(t => t.RevokedAt, DateTime.UtcNow)
            .SetProperty(t => t.UpdatedAt, DateTime.UtcNow), ct);
}