// Services/SlugGenerator.cs
using System.Text.RegularExpressions;

namespace ECommerce.Api.Services;

public static class SlugGenerator
{
    public static string Generate(string value, int maxLength)
    {
        var slug = Regex.Replace(value.ToLowerInvariant(), "[^a-z0-9]+", "-").Trim('-');
        return slug.Length <= maxLength ? slug : slug[..maxLength].TrimEnd('-');
    }
}