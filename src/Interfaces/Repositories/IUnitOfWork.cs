// Interfaces/Repositories/IUnitOfWork.cs
namespace ECommerce.Api.Interfaces.Repositories;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct);
    Task ExecuteInTransactionAsync(Func<Task> action, CancellationToken ct);
}