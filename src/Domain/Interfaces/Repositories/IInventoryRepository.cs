using Domain.Entities;
using Domain.Models.Filters;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces.Repositories
{
    public interface IInventoryRepository
    {
        Task<(IReadOnlyList<ProductVariant> Items, int TotalCount)> GetPagedAsync(int pageIndex, int pageSize, string search, InventoryFilter filter, CancellationToken ct = default);
        Task<Inventory?> GetByIdAsync(Guid inventoryId, CancellationToken ct = default);
        Task<Inventory?> UpdateAsync(Inventory inventory, CancellationToken ct = default);
        Task<StockMovement?> AddStockMovementRecordAsync(StockMovement stockMovement, CancellationToken ct = default);

        Task<List<Inventory>> GetByIdsWithVariantAndProductAsync(IEnumerable<Guid> ids, CancellationToken ct = default);
        Task UpdateRangeAsync(IEnumerable<Inventory> inventories, CancellationToken ct = default);
    }
}
