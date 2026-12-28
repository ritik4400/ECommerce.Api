// Settings/JwtSettings.cs
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.Settings;

public class JwtSettings
{
    [Required, MinLength(32)] public string Key { get; set; } = null!;
    [Required] public string Issuer { get; set; } = null!;
    [Required] public string Audience { get; set; } = null!;
    [Range(1, 60)] public int AccessTokenMinutes { get; set; } = 15;
    [Range(1, 90)] public int RefreshTokenDays { get; set; } = 7;
}