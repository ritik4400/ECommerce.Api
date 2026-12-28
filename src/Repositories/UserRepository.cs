// Repositories/UserRepository.cs
using ECommerce.Api.src.Data;
using ECommerce.Api.DTOs;
using ECommerce.Api.Entities;
using ECommerce.Api.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Repositories;

public class UserRepository(ApplicationDbContext db) : IUserRepository
{
    public Task<User?> GetByIdAsync(Guid id, CancellationToken ct) =>
        db.Users.FirstOrDefaultAsync(u => u.Id == id, ct);

    public Task<User?> GetByEmailAsync(string email, CancellationToken ct) =>
        db.Users.FirstOrDefaultAsync(u => u.Email == email, ct);

    public Task<bool> EmailExistsAsync(string email, CancellationToken ct) =>
        db.Users.AnyAsync(u => u.Email == email, ct);

    public async Task<(List<User> Items, int Total)> SearchAsync(UserQuery q, CancellationToken ct)
    {
        var query = db.Users.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var pattern = LikePattern.Contains(q.Search);
            query = query.Where(u =>
                EF.Functions.ILike(u.FullName, pattern, @"\") ||
                EF.Functions.ILike(u.Email, pattern, @"\"));
        }

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(u => u.CreatedAt).ThenBy(u => u.Id)
            .Skip((q.Page - 1) * q.PageSize)
            .Take(q.PageSize)
            .ToListAsync(ct);

        return (items, total);
    }

    public void Add(User user) => db.Users.Add(user);
}