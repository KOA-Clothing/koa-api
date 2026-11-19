namespace Domain.Interfaces
{
    /// <summary>
    /// Wraps multiple repository operations in a single database transaction.
    /// Repositories share the same scoped DbContext, so their SaveChanges calls
    /// participate in the transaction until it is committed or rolled back.
    /// </summary>
    public interface IUnitOfWork : IAsyncDisposable
    {
        Task BeginTransactionAsync(CancellationToken ct = default);
        Task CommitAsync(CancellationToken ct = default);
        Task RollbackAsync(CancellationToken ct = default);
        bool IsActive { get; }
    }
}
