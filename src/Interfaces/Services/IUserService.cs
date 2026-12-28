// Interfaces/Services/IUserService.cs
using ECommerce.Api.DTOs;
using ECommerce.Api.Entities.Enums;

namespace ECommerce.Api.Interfaces.Services;

public interface IUserService
{
    Task<UserResponse> GetByIdAsync(Guid id, CancellationToken ct);
    Task<PagedResult<UserResponse>> SearchAsync(UserQuery query, CancellationToken ct);
    Task<UserResponse> UpdateProfileAsync(Guid id, UpdateProfileRequest request, CancellationToken ct);
    Task ChangePasswordAsync(Guid id, ChangePasswordRequest request, CancellationToken ct);
    Task<UserResponse> SetActiveAsync(Guid adminId, Guid id, bool isActive, CancellationToken ct);
    Task<UserResponse> SetRoleAsync(Guid adminId, Guid id, UserRole role, CancellationToken ct);
}