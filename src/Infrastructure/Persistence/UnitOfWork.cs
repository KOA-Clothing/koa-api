using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Infrastructure.Persistence
{
    /// <summary>
    /// EF Core backed unit of work. The transaction uses the same connection as
    /// the scoped <see cref="ApplicationDbContext"/>, so repository
    /// <c>SaveChangesAsync</c> calls and raw SQL commands share one transaction.
    /// </summary>
    public sealed class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _dbContext;
        private IDbContextTransaction? _transaction;

        public UnitOfWork(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public bool IsActive => _transaction is not null;

        public async Task BeginTransactionAsync(CancellationToken ct = default)
        {
            if (_transaction is not null)
            {
                throw new InvalidOperationException("A transaction is already active for this unit of work.");
            }

            _transaction = await _dbContext.Database.BeginTransactionAsync(ct);
        }

        public async Task CommitAsync(CancellationToken ct = default)
        {
            var transaction = _transaction
                ?? throw new InvalidOperationException("No active transaction to commit.");

            try
            {
                await transaction.CommitAsync(ct);
            }
            finally
            {
                await DisposeTransactionAsync();
            }
        }

        public async Task RollbackAsync(CancellationToken ct = default)
        {
            if (_transaction is null)
            {
                return;
            }

            try
            {
                await _transaction.RollbackAsync(ct);
            }
            catch (Exception)
            {
                // Rollback is a cleanup operation: never mask the original error.
            }
            finally
            {
                await DisposeTransactionAsync();
            }
        }

        public async ValueTask DisposeAsync()
        {
            await DisposeTransactionAsync();
        }

        private async Task DisposeTransactionAsync()
        {
            var transaction = _transaction;
            _transaction = null;

            if (transaction is not null)
            {
                await transaction.DisposeAsync();
            }
        }
    }
}
