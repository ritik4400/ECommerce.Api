// Repositories/LikePattern.cs
namespace ECommerce.Api.Repositories;

public static class LikePattern
{
    public static string Contains(string term) =>
        $"%{term.Trim().Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_")}%";
}