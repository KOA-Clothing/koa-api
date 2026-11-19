using Domain.Entities;

namespace Domain.Interfaces.Repositories
{
    public interface IOrderRepository
    {
        Task<Order?> FindByIdAsync(Guid orderId, CancellationToken ct = default);

        /// <summary>
        /// Loads an order together with its items, payments and status history.
        /// </summary>
        Task<Order?> FindByIdWithDetailsAsync(Guid orderId, CancellationToken ct = default);

        /// <summary>
        /// Acquires a PostgreSQL row lock on an order for the duration of the
        /// current transaction, serialising concurrent payment/cancel workflows.
        /// </summary>
        Task LockOrderAsync(Guid orderId, CancellationToken ct = default);

        /// <summary>
        /// Returns a batch of pending orders whose payment reservation has expired.
        /// </summary>
        Task<IReadOnlyList<Guid>> GetExpiredPendingReservationIdsAsync(DateTimeOffset now, int batchSize, CancellationToken ct = default);

        /// <summary>
        /// Inserts a status-history row independently of the order graph so it
        /// is never mistaken for an existing row by <c>DbSet.Update</c>.
        /// </summary>
        Task AddStatusHistoryAsync(OrderStatusHistory history, CancellationToken ct = default);

        Task<Order?> FindByOrderNumberAsync(string orderNumber, CancellationToken ct = default);
        Task AddAsync(Order order, CancellationToken ct = default);
        Task UpdateAsync(Order order, CancellationToken ct = default);
    }
}
