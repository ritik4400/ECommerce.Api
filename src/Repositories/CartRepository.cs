// Repositories/CartRepository.cs
using ECommerce.Api.src.Data;
using ECommerce.Api.Entities;
using ECommerce.Api.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Repositories;

public class CartRepository(ApplicationDbContext db) : ICartRepository
{
    public Task<Cart?> GetByUserIdAsync(Guid userId, CancellationToken ct) =>
        db.Carts
            .Include(c => c.Items).ThenInclude(i => i.Product).ThenInclude(p => p.Category)
            .Include(c => c.Items).ThenInclude(i => i.Product).ThenInclude(p => p.Images)
            .AsSingleQuery()   // one consistent snapshot for checkout
            .FirstOrDefaultAsync(c => c.UserId == userId, ct);

    public void Add(Cart cart) => db.Carts.Add(cart);
}