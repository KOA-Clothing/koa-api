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

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .Include(p => p.ProductImages.Where(pi => pi.DeletedAt == null))
                    .ThenInclude(pi => pi.Color)
                .Include(p => p.Variants.Where(v => v.DeletedAt == null))
                    .ThenInclude(v => v.Color)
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

        public async Task<List<ProductImage>> GetImagesByProductIdAsync(Guid productId, CancellationToken ct = default)
        {
            return await _dbContext.ProductImages
                .Where(pi => pi.ProductId == productId && pi.DeletedAt == null)
                .Include(pi => pi.Color)
                .ToListAsync();
        }

        public async Task<ProductImage?> GetPrimaryImageAsync(Guid productId, CancellationToken ct = default)
        {
            return await _dbContext.ProductImages
                .FirstOrDefaultAsync(pi =>
                    pi.ProductId == productId &&
                    pi.DeletedAt == null &&
                    pi.IsPrimary == true);
        }

        public async Task<ProductImage?> GetByIdAsync(Guid productId, Guid imageId, CancellationToken ct = default)
        {
            return await _dbContext.ProductImages
                .FirstOrDefaultAsync(pi => 
                    pi.ProductId == productId && 
                    pi.Id == imageId &&
                    pi.DeletedAt == null);
        }

        public async Task<ProductImage?> UpdateAsync(ProductImage updated, CancellationToken ct = default)
        {
            updated.UpdatedAt = DateTimeOffset.UtcNow;

            _dbContext.ProductImages.Update(updated);
            await _dbContext.SaveChangesAsync(ct);

            await _dbContext.Entry(updated)
                .Reference(p => p.Color)
                .LoadAsync(ct);

            return updated;
        }

        public async Task<ProductImage?> DeleteAsync(ProductImage deleted, CancellationToken ct = default)
        {
            // Soft delete the image
            deleted.DeletedAt = DateTimeOffset.UtcNow;
            _dbContext.ProductImages.Update(deleted);

            // If the image being deleted was the primary image, reassign primary status
            if (deleted.IsPrimary)
            {
                deleted.IsPrimary = false; // Reset the deleted image's primary flag

                // Try to find another active image for the same product
                // Order by matching color first (if applicable), then by oldest creation date
                var nextPrimaryImage = await _dbContext.ProductImages
                    .Where(pi => pi.ProductId == deleted.ProductId
                              && pi.DeletedAt == null
                              && pi.Id != deleted.Id)
                    .OrderByDescending(pi => deleted.ColorId != null && pi.ColorId == deleted.ColorId)
                    .ThenBy(pi => pi.CreatedAt)
                    .FirstOrDefaultAsync(ct);

                if (nextPrimaryImage != null)
                {
                    nextPrimaryImage.IsPrimary = true;
                    _dbContext.ProductImages.Update(nextPrimaryImage);
                }
            }

            await _dbContext.SaveChangesAsync(ct);
            return deleted;
        }
    }
}
