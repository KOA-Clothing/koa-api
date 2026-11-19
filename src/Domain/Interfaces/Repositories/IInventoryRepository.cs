using Domain.Entities;
using Domain.Models.Filters;

namespace Domain.Interfaces.Repositories
{
    public interface IInventoryRepository
    {
        Task<(IReadOnlyList<ProductVariant> Items, int TotalCount)> GetPagedAsync(int pageIndex, int pageSize, string search, InventoryFilter filter, CancellationToken ct = default);
        Task<Inventory?> GetByIdAsync(Guid inventoryId, CancellationToken ct = default);
        Task<Inventory?> UpdateAsync(Inventory inventory, CancellationToken ct = default);
        Task<StockMovement?> AddStockMovementRecordAsync(StockMovement stockMovement, CancellationToken ct = default);
        Task<List<Inventory>> GetByIdsWithVariantAndProductAsync(IEnumerable<Guid> ids, CancellationToken ct = default);

        /// <summary>
        /// Atomically reserves stock only when enough unreserved quantity is available.
        /// </summary>
        /// <returns><c>true</c> when the row was updated; <c>false</c> when stock is insufficient.</returns>
        Task<bool> TryReserveStockAsync(Guid inventoryId, int quantity, CancellationToken ct = default);

        /// <summary>
        /// Atomically deducts physical and reserved stock after payment confirmation.
        /// </summary>
        Task ConfirmReservedStockAsync(Guid inventoryId, int quantity, CancellationToken ct = default);

        /// <summary>
        /// Atomically returns previously reserved stock to the available pool.
        /// </summary>
        Task ReleaseReservedStockAsync(Guid inventoryId, int quantity, CancellationToken ct = default);
    }
}
