// Repositories/UnitOfWork.cs
using ECommerce.Api.src.Data;
using ECommerce.Api.Interfaces.Repositories;

namespace ECommerce.Api.Repositories;

public class UnitOfWork(ApplicationDbContext db) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken ct) => db.SaveChangesAsync(ct);

    public async Task ExecuteInTransactionAsync(Func<Task> action, CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        await action();
        await transaction.CommitAsync(ct);   // any exception before this rolls back
    }
}