using Domain.Entities;
using Domain.Interfaces.Repositories;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Net.WebRequestMethods;

namespace Infrastructure.Repositories
{
    public class ProductImageRepository : IProductImageRepository
    {
        private readonly ApplicationDbContext _dbContext;
        public ProductImageRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedAsync(int pageIndex, int pageSize, string search, CancellationToken ct = default)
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

            //if (filter.ProductId.HasValue)
            //{
            //    var productId = filter.ProductId.Value;
            //    query = query.Where(p => p.Id == productId);
            //}

            //if (filter.ColorId.HasValue)
            //{
            //    var colorId = filter.ColorId.Value;
            //    query = query.Where(p => p.Variants
            //        .Any(v => v.ColorId == colorId && v.DeletedAt == null));
            //}

            //if (filter.Size.HasValue)
            //{
            //    var size = filter.Size.Value;
            //    query = query.Where(p => p.Variants
            //        .Any(v => v.Size == size && v.DeletedAt == null));
            //}

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .Include(p => p.ProductImages)
                    .ThenInclude(pi => pi.Color) // Include color for mapping the nested ColorDto
                .OrderBy(p => p.Name)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, totalCount);
        }
    }
}
