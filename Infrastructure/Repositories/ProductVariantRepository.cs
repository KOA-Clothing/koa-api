using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces.Repositories;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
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

        public async Task<(IReadOnlyList<ProductVariant> Items, int TotalCount)> GetPagedAsync(int pageIndex, int pageSize, string search, CancellationToken ct = default)
        {
            var query = _dbContext.ProductVariants.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var searchLower = search.Trim().ToLower();

                query = query.Where(v =>
                    v.Product.Name.ToLower().Contains(searchLower) ||
                    (v.Product.Description != null && v.Product.Description.ToLower().Contains(searchLower))
                );
            }

            var productIdsQuery = query.Select(v => v.ProductId).Distinct();
            var totalCount = await productIdsQuery.CountAsync(ct);

            var paginatedProductIds = await _dbContext.Products
                .Where(p => productIdsQuery.Contains(p.Id))
                .OrderBy(p => p.Name)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .Select(p => p.Id)
                .ToListAsync(ct);

            var items = await _dbContext.ProductVariants
                .Include(v => v.Product)
                .Include(v => v.Color)
                .Where(v => paginatedProductIds.Contains(v.ProductId))
                .OrderBy(v => v.Product.Name)
                .ToListAsync(ct);

            return (items, totalCount);
        }

        public async Task<bool> IsVariantExist(Guid productId, Guid colorId, ClothingSize size, CancellationToken ct)
        {
            var varnt = await _dbContext.ProductVariants.FirstOrDefaultAsync(v =>
                v.ProductId == productId &&
                v.ColorId == colorId &&
                v.Size == size && 
                v.DeletedAt == null, ct);

            if(varnt == null)
            {
                return false;
            }

            return true;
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
