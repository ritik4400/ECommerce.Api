// Interfaces/Repositories/IOrderRepository.cs
using ECommerce.Api.DTOs;
using ECommerce.Api.Entities;

namespace ECommerce.Api.Interfaces.Repositories;

public interface IOrderRepository
{
    // userId = null means any user (admin)
    Task<Order?> GetByIdAsync(Guid id, Guid? userId, CancellationToken ct);
    Task<(List<Order> Items, int Total)> SearchAsync(Guid? userId, OrderQuery query, CancellationToken ct);
    void Add(Order order);
}