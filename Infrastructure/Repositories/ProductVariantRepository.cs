using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces.Repositories;
using Domain.Models.Filters;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Infrastructure.Repositories
{
    public class ProductVariantRepository : IProductVariantRepository
    {
        private readonly ApplicationDbContext _dbContext;
        public ProductVariantRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ProductVariant?> CreateAsync(ProductVariant variant, CancellationToken ct = default)
        {
            variant.CreatedAt = DateTimeOffset.UtcNow;

            var varnt = await _dbContext.ProductVariants.AddAsync(variant, ct);

            // add inventory for the new variant
            var inventory = new Inventory
            {
                Id = Guid.NewGuid(),
                VariantId = varnt.Entity.Id,
                Quantity = 0,
                LowStockThreshold = 5,
                ReservedQuantity = 0,
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow
            };

            await _dbContext.Inventories.AddAsync(inventory, ct);

            await _dbContext.SaveChangesAsync(ct);

            await varnt.Reference(v => v.Color).LoadAsync(ct);
            await varnt.Reference(v => v.Product).LoadAsync(ct);

            return varnt.Entity;
        }

        public async Task<ProductVariant?> DeleteAsync(ProductVariant variant, CancellationToken ct = default)
        {
            variant.DeletedAt = DateTimeOffset.UtcNow;

            _dbContext.ProductVariants.Update(variant);
            await _dbContext.SaveChangesAsync(ct);

            await _dbContext.Entry(variant)
                .Reference(v => v.Product)
                .LoadAsync(ct);

            await _dbContext.Entry(variant)
                .Reference(v => v.Color)
                .LoadAsync(ct);

            return variant;
        }

        public async Task<ProductVariant?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            return await _dbContext.ProductVariants.FirstOrDefaultAsync(p => p.Id == id && p.DeletedAt == null, ct);
        }

        public async Task<ProductVariant?> GetByParamsAsync(Guid productId, Guid colorId, ClothingSize size, CancellationToken ct = default)
        {
            return await _dbContext.ProductVariants
                .Include(v => v.Product)
                .Include(v => v.Color)
                .FirstOrDefaultAsync(v =>
                    v.ProductId == productId &&
                    v.ColorId == colorId &&
                    v.Size == size &&
                    v.DeletedAt == null);
        }

        public async Task<ProductVariant?> GetBySkuAsync(string Sku, CancellationToken ty = default)
        {
            return await _dbContext.ProductVariants.FirstOrDefaultAsync(v => v.Sku == Sku && v.DeletedAt == null);
        }

        public async Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedAsync(int pageIndex, int pageSize, string search, ProductVariantFilter filter, CancellationToken ct = default)
        {
            var query = _dbContext.Products.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var searchLower = search.Trim().ToLower();

                query = query.Where(p =>
                    p.Name.ToLower().Contains(searchLower) ||
                    (p.Description != null && p.Description.ToLower().Contains(searchLower))
                );
            }

            if (filter.ProductId.HasValue)
            {
                var productId = filter.ProductId.Value;
                query = query.Where(p => p.Id == productId);
            }

            if (filter.ColorId.HasValue)
            {
                var colorId = filter.ColorId.Value;
                query = query.Where(p => p.Variants
                    .Any(v => v.ColorId == colorId && v.DeletedAt == null));
            }

            if (filter.Size.HasValue)
            {
                var size = filter.Size.Value;
                query = query.Where(p => p.Variants
                    .Any(v => v.Size == size && v.DeletedAt == null));
            }

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .Include(p => p.Variants)
                    .ThenInclude(v => v.Color) // Include color for mapping
                .OrderBy(p => p.Name)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, totalCount);
        }

        public async Task<List<Domain.Entities.Color>> GetRelatedColorsByProductIdAsync(Guid productId, CancellationToken ct = default)
        {
            return await _dbContext.ProductVariants
                .Where(pv => pv.ProductId == productId && pv.DeletedAt == null)
                .Select(pv => pv.Color).Where(c => c.DeletedAt == null)
                .Distinct()
                .ToListAsync(ct);
        }

        public async Task<int> GetVariantCountAsync(Guid productId, CancellationToken ct = default)
        {
            return await _dbContext.ProductVariants
                .Where(pv => pv.ProductId == productId && pv.DeletedAt == null)
                .CountAsync(ct);
        }

        public async Task<ProductVariant?> UpdateAsync(ProductVariant variant, CancellationToken ct = default)
        {
            variant.UpdatedAt = DateTimeOffset.UtcNow;

            _dbContext.ProductVariants.Update(variant);
            await _dbContext.SaveChangesAsync(ct);

            await _dbContext.Entry(variant)
                .Reference(v => v.Product)
                .LoadAsync(ct);

            await _dbContext.Entry(variant)
                .Reference(v => v.Color)
                .LoadAsync(ct);

            return variant;
        }
    }
}
