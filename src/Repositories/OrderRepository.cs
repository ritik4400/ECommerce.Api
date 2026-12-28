// Repositories/OrderRepository.cs
using ECommerce.Api.src.Data;
using ECommerce.Api.DTOs;
using ECommerce.Api.Entities;
using ECommerce.Api.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Repositories;

public class OrderRepository(ApplicationDbContext db) : IOrderRepository
{
    public Task<Order?> GetByIdAsync(Guid id, Guid? userId, CancellationToken ct) =>
        db.Orders
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .Include(o => o.Payment)
            .Include(o => o.StatusHistory)
            .AsSplitQuery()
            .FirstOrDefaultAsync(o => o.Id == id && (userId == null || o.UserId == userId), ct);

    public async Task<(List<Order> Items, int Total)> SearchAsync(
        Guid? userId, OrderQuery q, CancellationToken ct)
    {
        var query = db.Orders.AsNoTracking();
        if (userId is not null) query = query.Where(o => o.UserId == userId);
        if (q.Status is { } status) query = query.Where(o => o.Status == status);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(o => o.CreatedAt).ThenBy(o => o.Id)
            .Skip((q.Page - 1) * q.PageSize)
            .Take(q.PageSize)
            .Include(o => o.Items)
            .ToListAsync(ct);

        return (items, total);
    }

    public void Add(Order order) => db.Orders.Add(order);
}