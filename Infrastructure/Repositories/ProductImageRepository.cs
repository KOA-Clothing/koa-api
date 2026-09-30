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

        public async Task<ProductImage?> CreateAsync(ProductImage productImage, CancellationToken ct = default)
        {
            productImage.CreatedAt = DateTimeOffset.UtcNow;

            var newImage = await _dbContext.ProductImages.AddAsync(productImage, ct);
            await _dbContext.SaveChangesAsync(ct);
            await newImage.Reference(v => v.Color).LoadAsync(ct);

            return newImage.Entity;
        }

        public async Task<(int TotalImageCount, int ColorAssignedImageCount)> GetCountAsync(Guid productId, Guid? colorId, CancellationToken ct = default)
        {
            var query = _dbContext.Set<ProductImage>()
                .Where(x => x.ProductId == productId && x.DeletedAt == null);

            var result = await query
                .GroupBy(x => 1)
                .Select(g => new
                {
                    TotalImageCount = g.Count(),
                    ColorAssignedImageCount = g.Count(x => colorId.HasValue
                        ? x.ColorId == colorId.Value
                        : x.ColorId != null)
                }).FirstOrDefaultAsync(ct);

            return (
                TotalImageCount: result?.TotalImageCount ?? 0,
                ColorAssignedImageCount: result?.ColorAssignedImageCount ?? 0
            );
        }

        public async Task<int> GetMaxAllowedImagesAsync(Guid productId, CancellationToken ct = default)
        {
            var distinctColorCount = await _dbContext.ProductVariants
                .Where(pv => pv.ProductId == productId && pv.DeletedAt == null)
                .Select(pv => pv.ColorId)
                .Distinct()
                .CountAsync(ct);

            return Math.Max(10, distinctColorCount * 2);
        }
    }
}
