using Domain.Entities;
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
    }
}
