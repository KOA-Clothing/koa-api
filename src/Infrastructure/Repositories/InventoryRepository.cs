using Domain.Entities;
using Domain.Interfaces.Repositories;
using Domain.Models.Filters;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class InventoryRepository : IInventoryRepository
    {
        private readonly ApplicationDbContext _dbContext;
        public InventoryRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<StockMovement?> AddStockMovementRecordAsync(StockMovement stockMovement, CancellationToken ct = default)
        {
            stockMovement.CreatedAt = DateTimeOffset.UtcNow;
            _dbContext.StockMovements.Add(stockMovement);
            await _dbContext.SaveChangesAsync(ct);
            return stockMovement;
        }

        public async Task<Inventory?> GetByIdAsync(Guid inventoryId, CancellationToken ct = default)
        {
            return await _dbContext.Inventories.FirstOrDefaultAsync(i => i.Id == inventoryId && i.DeletedAt == null, ct);
        }

        public async Task<List<Inventory>> GetByIdsWithVariantAndProductAsync(IEnumerable<Guid> ids, CancellationToken ct = default)
        {
            return await _dbContext.Inventories
                .Where(i => ids.Contains(i.Id))
                .Include(i => i.Variant)
                    .ThenInclude(v => v.Product)
                        .ThenInclude(p => p.Category)
                .Include(i => i.Variant)
                    .ThenInclude(v => v.Product)
                        .ThenInclude(p => p.ProductImages)
                .Include(i => i.Variant)
                    .ThenInclude(v => v.Color)
                .ToListAsync(ct);
        }

        public async Task<(IReadOnlyList<ProductVariant> Items, int TotalCount)> GetPagedAsync(int pageIndex, int pageSize, string search, InventoryFilter filter, CancellationToken ct = default)
        {
            // The inventory table's row is a single product variant, so the
            // variant is the unit of filtering, counting AND pagination. The
            // previous product-rooted query kept a product when ANY variant
            // matched and then the handler's SelectMany expanded EVERY variant
            // of that product, which is why a color/size/variantId filter
            // returned extra rows. Soft-deleted variants are excluded by the
            // global query filter; the Products.Any guard below does the same
            // for variants whose parent product was soft-deleted (deleting a
            // product does not cascade to its variants).
            var query = _dbContext.ProductVariants
                .Where(v => _dbContext.Products.Any(p => p.Id == v.ProductId))
                .Include(v => v.Product)
                .Include(v => v.Color)
                .Include(v => v.Inventory)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var searchLower = search.Trim().ToLower();

                query = query.Where(v =>
                    v.Product.Name.ToLower().Contains(searchLower) ||
                    (v.Product.Description != null && v.Product.Description.ToLower().Contains(searchLower))
                );
            }

            if (filter.ProductId.HasValue)
            {
                var productId = filter.ProductId.Value;
                query = query.Where(v => v.ProductId == productId);
            }

            if (filter.VariantId.HasValue)
            {
                var variantId = filter.VariantId.Value;
                query = query.Where(v => v.Id == variantId);
            }

            if (filter.ColorId.HasValue)
            {
                var colorId = filter.ColorId.Value;
                query = query.Where(v => v.ColorId == colorId);
            }

            if (filter.Size.HasValue)
            {
                var size = filter.Size.Value;
                query = query.Where(v => v.Size == size);
            }

            var totalCount = await query.CountAsync(ct);

            // Deterministic, stable ordering (product -> color -> size) so
            // pagination can't duplicate/skip rows across pages. Mirrors the
            // order the table displays.
            var items = await query
                .OrderBy(v => v.Product.Name)
                .ThenBy(v => v.Color.Name)
                .ThenBy(v => v.Size)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, totalCount);
        }

        public async Task<Inventory?> UpdateAsync(Inventory inventory, CancellationToken ct = default)
        {
            inventory.UpdatedAt = DateTimeOffset.UtcNow;
            _dbContext.Inventories.Update(inventory);
            await _dbContext.SaveChangesAsync(ct);
            return inventory;
        }

        public async Task<bool> TryReserveStockAsync(Guid inventoryId, int quantity, CancellationToken ct = default)
        {
            // Single conditional UPDATE: the database evaluates availability and
            // increments the reservation atomically, so concurrent orders cannot
            // both reserve the same units.
            var now = DateTimeOffset.UtcNow;

            var rowsAffected = await _dbContext.Inventories
                .Where(i => i.Id == inventoryId
                         && i.DeletedAt == null
                         && (i.Quantity - i.ReservedQuantity) >= quantity)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(i => i.ReservedQuantity, i => i.ReservedQuantity + quantity)
                    .SetProperty(i => i.UpdatedAt, now), ct);

            return rowsAffected == 1;
        }

        public async Task ConfirmReservedStockAsync(Guid inventoryId, int quantity, CancellationToken ct = default)
        {
            var now = DateTimeOffset.UtcNow;

            await _dbContext.Inventories
                .IgnoreQueryFilters()
                .Where(i => i.Id == inventoryId)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(i => i.Quantity, i => Math.Max(0, i.Quantity - quantity))
                    .SetProperty(i => i.ReservedQuantity, i => Math.Max(0, i.ReservedQuantity - quantity))
                    .SetProperty(i => i.UpdatedAt, now), ct);
        }

        public async Task ReleaseReservedStockAsync(Guid inventoryId, int quantity, CancellationToken ct = default)
        {
            var now = DateTimeOffset.UtcNow;

            await _dbContext.Inventories
                .IgnoreQueryFilters()
                .Where(i => i.Id == inventoryId)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(i => i.ReservedQuantity, i => Math.Max(0, i.ReservedQuantity - quantity))
                    .SetProperty(i => i.UpdatedAt, now), ct);
        }
    }
}
