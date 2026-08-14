namespace PurchaseOrderProcessing.Application.Interfaces;

public interface IUnitOfWork
{
    Task<ITransaction> BeginTransactionAsync();

    Task<int> SaveChangesAsync();
}

public interface ITransaction : IAsyncDisposable
{
    Task CommitAsync();

    Task RollbackAsync();
}