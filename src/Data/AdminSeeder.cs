// Data/AdminSeeder.cs
using ECommerce.Api.Entities;
using ECommerce.Api.Entities.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.src.Data;

public static class AdminSeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration config)
    {
        var email = config["Admin:Email"]?.Trim().ToLowerInvariant();
        var password = config["Admin:Password"];
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password)) return;

        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        if (await db.Users.AnyAsync(u => u.Email == email)) return;

        var admin = new User { FullName = "Admin", Email = email, Role = UserRole.Admin };
        admin.PasswordHash = scope.ServiceProvider
            .GetRequiredService<IPasswordHasher<User>>().HashPassword(admin, password);

        db.Users.Add(admin);
        await db.SaveChangesAsync();
    }
}