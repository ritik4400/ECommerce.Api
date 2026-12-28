// Settings/SupabaseSettings.cs
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.Settings;

public class SupabaseSettings
{
    [Required, Url] public string Url { get; set; } = null!;
    [Required] public string SecretKey { get; set; } = null!;
    [Required] public string Bucket { get; set; } = "product-images";
}