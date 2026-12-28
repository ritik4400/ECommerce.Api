// DTOs/UserDtos.cs
using System.ComponentModel.DataAnnotations;
using ECommerce.Api.Entities.Enums;

namespace ECommerce.Api.DTOs;

public record UserResponse(
    Guid Id, string FullName, string Email, string? PhoneNumber,
    UserRole Role, bool IsActive, DateTime CreatedAt);

public record UpdateProfileRequest(
    [Required, StringLength(100)] string FullName,
    [Phone, StringLength(20)] string? PhoneNumber);

public record ChangePasswordRequest(
    [Required, StringLength(100)] string CurrentPassword,
    [Required, StringLength(100, MinimumLength = 8)] string NewPassword);

public record UpdateUserStatusRequest([Required] bool? IsActive);

public record UpdateUserRoleRequest(
    [Required, EnumDataType(typeof(UserRole))] UserRole? Role);

public class UserQuery
{
    [StringLength(100)] public string? Search { get; set; }
    [Range(1, 10000)] public int Page { get; set; } = 1;
    [Range(1, 50)] public int PageSize { get; set; } = 20;
}