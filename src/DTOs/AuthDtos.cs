// DTOs/AuthDtos.cs
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.DTOs;

public record RegisterRequest(
    [Required, StringLength(100)] string FullName,
    [Required, EmailAddress, StringLength(256)] string Email,
    [Required, StringLength(100, MinimumLength = 8)] string Password,
    [Phone, StringLength(20)] string? PhoneNumber);

public record LoginRequest(
    [Required, EmailAddress] string Email,
    [Required, StringLength(100)] string Password);

public record RefreshRequest([Required] string RefreshToken);

public record AuthResponse(string AccessToken, DateTime AccessTokenExpiresAt, string RefreshToken);