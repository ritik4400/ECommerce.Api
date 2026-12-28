// Repositories/AddressRepository.cs
using ECommerce.Api.src.Data;
using ECommerce.Api.Entities;
using ECommerce.Api.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Repositories;

public class AddressRepository(ApplicationDbContext db) : IAddressRepository
{
    public Task<List<Address>> GetByUserAsync(Guid userId, CancellationToken ct) =>
        db.Addresses.Where(a => a.UserId == userId)
            .OrderByDescending(a => a.IsDefault)
            .ThenByDescending(a => a.CreatedAt)
            .ToListAsync(ct);

    public Task<Address?> GetAsync(Guid userId, Guid id, CancellationToken ct) =>
        db.Addresses.FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId, ct);

    public Task ClearDefaultAsync(Guid userId, Guid exceptId, CancellationToken ct) =>
        db.Addresses
            .Where(a => a.UserId == userId && a.IsDefault && a.Id != exceptId)
            .ExecuteUpdateAsync(s => s
                .SetProperty(a => a.IsDefault, false)
                .SetProperty(a => a.UpdatedAt, DateTime.UtcNow), ct);

    public void Add(Address address) => db.Addresses.Add(address);

    public void Remove(Address address) => db.Addresses.Remove(address);
}