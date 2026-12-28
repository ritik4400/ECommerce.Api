// Interfaces/Repositories/IUserRepository.cs
using ECommerce.Api.DTOs;
using ECommerce.Api.Entities;

namespace ECommerce.Api.Interfaces.Repositories;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<User?> GetByEmailAsync(string email, CancellationToken ct);
    Task<bool> EmailExistsAsync(string email, CancellationToken ct);
    Task<(List<User> Items, int Total)> SearchAsync(UserQuery query, CancellationToken ct);
    void Add(User user);
}