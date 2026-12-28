// Controllers/ClaimsPrincipalExtensions.cs
using System.Security.Claims;

namespace ECommerce.Api.Controllers;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal user) => Guid.Parse(user.FindFirstValue("sub")!);
}