// Services/UserService.cs
using ECommerce.Api.DTOs;
using ECommerce.Api.Entities;
using ECommerce.Api.Entities.Enums;
using ECommerce.Api.Exceptions;
using ECommerce.Api.Interfaces.Repositories;
using ECommerce.Api.Interfaces.Services;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Api.Services;

public class UserService(
    IUserRepository users,
    IRefreshTokenRepository refreshTokens,
    IUnitOfWork unitOfWork,
    IPasswordHasher<User> hasher) : IUserService
{
    public async Task<UserResponse> GetByIdAsync(Guid id, CancellationToken ct) =>
        ToResponse(await FindAsync(id, ct));

    public async Task<PagedResult<UserResponse>> SearchAsync(UserQuery query, CancellationToken ct)
    {
        var (items, total) = await users.SearchAsync(query, ct);
        return new(items.Select(ToResponse).ToList(), query.Page, query.PageSize, total);
    }

    public async Task<UserResponse> UpdateProfileAsync(
        Guid id, UpdateProfileRequest request, CancellationToken ct)
    {
        var user = await FindAsync(id, ct);
        user.FullName = request.FullName.Trim();
        user.PhoneNumber = request.PhoneNumber?.Trim();

        await unitOfWork.SaveChangesAsync(ct);
        return ToResponse(user);
    }

    public async Task ChangePasswordAsync(Guid id, ChangePasswordRequest request, CancellationToken ct)
    {
        var user = await FindAsync(id, ct);
        if (hasher.VerifyHashedPassword(user, user.PasswordHash, request.CurrentPassword)
            == PasswordVerificationResult.Failed)
            throw new BadRequestException("Current password is incorrect.");

        user.PasswordHash = hasher.HashPassword(user, request.NewPassword);
        await SaveAndEndSessionsAsync(user.Id, ct);
    }

    public async Task<UserResponse> SetActiveAsync(Guid adminId, Guid id, bool isActive, CancellationToken ct)
    {
        EnsureNotSelf(adminId, id);
        var user = await FindAsync(id, ct);
        user.IsActive = isActive;

        await SaveAndEndSessionsAsync(id, ct);
        return ToResponse(user);
    }

    public async Task<UserResponse> SetRoleAsync(Guid adminId, Guid id, UserRole role, CancellationToken ct)
    {
        EnsureNotSelf(adminId, id);
        var user = await FindAsync(id, ct);
        user.Role = role;

        await SaveAndEndSessionsAsync(id, ct);
        return ToResponse(user);
    }

    private Task SaveAndEndSessionsAsync(Guid userId, CancellationToken ct) =>
        unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            await unitOfWork.SaveChangesAsync(ct);
            await refreshTokens.RevokeAllForUserAsync(userId, ct);
        }, ct);

    private static void EnsureNotSelf(Guid adminId, Guid id)
    {
        if (adminId == id) throw new BadRequestException("You cannot change your own role or status.");
    }

    private async Task<User> FindAsync(Guid id, CancellationToken ct) =>
        await users.GetByIdAsync(id, ct) ?? throw new NotFoundException("User not found.");

    private static UserResponse ToResponse(User u) =>
        new(u.Id, u.FullName, u.Email, u.PhoneNumber, u.Role, u.IsActive, u.CreatedAt);
}