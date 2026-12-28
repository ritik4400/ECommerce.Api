// Data/DevDataSeeder.cs
using ECommerce.Api.Entities;
using Microsoft.EntityFrameworkCore;
using ECommerce.Api.src.Data;
namespace ECommerce.Api.Data;

public static class DevDataSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        if (await db.Categories.AnyAsync()) return;   // only on an empty catalog

        var electronics = new Category { Name = "Electronics", Slug = "electronics" };
        var phones = new Category { Name = "Phones", Slug = "phones", ParentCategory = electronics };
        var fashion = new Category { Name = "Fashion", Slug = "fashion" };
        db.Categories.AddRange(electronics, phones, fashion);

        db.Products.AddRange(
            Create(phones, "Demo Phone", "DEMO-PHONE", 14999, 20),
            Create(electronics, "Demo Headphones", "DEMO-HEAD", 1999, 35),
            Create(fashion, "Demo T-Shirt", "DEMO-TEE", 399, 50));

        await db.SaveChangesAsync();
    }

    private static Product Create(Category category, string name, string sku, decimal price, int stock) => new()
    {
        Category = category,
        Name = name,
        Sku = sku,
        Slug = $"{name}-{sku}".ToLowerInvariant().Replace(' ', '-'),
        Description = $"{name} for local testing.",
        Price = price,
        StockQuantity = stock,
        Images = [new ProductImage { Url = $"https://placehold.co/800x1000/png?text={Uri.EscapeDataString(name)}" }]
    };
}