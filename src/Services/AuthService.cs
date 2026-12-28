// Services/AuthService.cs
using ECommerce.Api.DTOs;
using ECommerce.Api.Entities;
using ECommerce.Api.Exceptions;
using ECommerce.Api.Interfaces.Repositories;
using ECommerce.Api.Interfaces.Services;
using ECommerce.Api.Settings;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace ECommerce.Api.Services;

public class AuthService(
    IUserRepository users,
    IRefreshTokenRepository refreshTokens,
    IUnitOfWork unitOfWork,
    ITokenService tokens,
    IPasswordHasher<User> hasher,
    IOptions<JwtSettings> options) : IAuthService
{
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct)
    {
        var email = Normalize(request.Email);
        if (await users.EmailExistsAsync(email, ct))
            throw new ConflictException("Email is already registered.");

        var user = new User
        {
            FullName = request.FullName.Trim(),
            Email = email,
            PhoneNumber = request.PhoneNumber
        };
        user.PasswordHash = hasher.HashPassword(user, request.Password);
        users.Add(user);

        return await IssueTokensAsync(user, ct);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct)
    {
        var user = await users.GetByEmailAsync(Normalize(request.Email), ct);

        // Same message for every failure, so attackers learn nothing
        if (user is null || !user.IsActive ||
            hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
            throw new UnauthorizedException("Invalid email or password.");

        return await IssueTokensAsync(user, ct);
    }

    public async Task<AuthResponse> RefreshAsync(string refreshToken, CancellationToken ct)
    {
        var stored = await refreshTokens.GetByHashAsync(tokens.Hash(refreshToken), ct)
            ?? throw new UnauthorizedException("Invalid refresh token.");

        if (stored.RevokedAt is not null)
        {
            await refreshTokens.RevokeAllForUserAsync(stored.UserId, ct);
            throw new UnauthorizedException("Invalid refresh token.");
        }

        if (stored.ExpiresAt <= DateTime.UtcNow || !stored.User.IsActive ||
            !await refreshTokens.TryRevokeAsync(stored.Id, ct))
            throw new UnauthorizedException("Invalid refresh token.");

        return await IssueTokensAsync(stored.User, ct);
    }

    public async Task LogoutAsync(string refreshToken, CancellationToken ct)
    {
        var stored = await refreshTokens.GetByHashAsync(tokens.Hash(refreshToken), ct);
        if (stored is not null)
            await refreshTokens.TryRevokeAsync(stored.Id, ct);
    }

    private async Task<AuthResponse> IssueTokensAsync(User user, CancellationToken ct)
    {
        var (accessToken, expiresAt) = tokens.CreateAccessToken(user);
        var refreshToken = tokens.CreateRefreshToken();

        refreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = tokens.Hash(refreshToken),
            ExpiresAt = DateTime.UtcNow.AddDays(options.Value.RefreshTokenDays)
        });

        await unitOfWork.SaveChangesAsync(ct);   // new user and token are saved together
        return new AuthResponse(accessToken, expiresAt, refreshToken);
    }

    private static string Normalize(string email) => email.Trim().ToLowerInvariant();
}