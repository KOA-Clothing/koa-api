using Domain.Entities;
using Domain.Interfaces.Repositories;
using Domain.Models;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Infrastructure.Repositories
{
    public class CatalogueRepository : ICatalogueRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public CatalogueRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Collection>> GetAllCollectionsAsync(CancellationToken ct = default)
        {
            return await _dbContext.Collections
                .AsNoTracking()
                .Where(c => c.DeletedAt == null && c.IsActive)
                .Include(c => c.ProductCollections)
                .ToListAsync(ct);
        }

        public async Task<List<Product>> GetCollectionItems(Guid collectionId, CancellationToken ct = default)
        {
            return await _dbContext.ProductCollections
                .AsNoTracking()
                .Where(pc => pc.CollectionId == collectionId
                         && pc.Product.DeletedAt == null
                         && pc.Product.IsActive)
                .Include(pc => pc.Product.Category)
                .Include(pc => pc.Product.ProductImages.Where(img => img.DeletedAt == null))
                .Select(pc => pc.Product)
                .ToListAsync(ct);
        }

        public async Task<(List<Product> Items, int TotalCount)> GetFeaturedProductsAsync(int pageIndex, int pageSize, CancellationToken ct = default)
        {
            var query = _dbContext.Products
                .AsNoTracking()
                .Where(p => p.DeletedAt == null && p.IsActive && p.IsFeatured);

            var totalCount = await query.CountAsync(ct);
            if (totalCount == 0)
            {
                return (new List<Product>(), 0);
            }

            var items = await query
                .OrderByDescending(p => p.UpdatedAt)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .Include(p => p.Category)
                .Include(p => p.ProductImages.Where(img => img.DeletedAt == null))
                .ToListAsync(ct);

            return (items, totalCount);
        }

        public async Task<(List<Product> Items, int TotalCount)> GetDiscountedProductsAsync(int pageIndex, int pageSize, CancellationToken ct = default)
        {
            var query = _dbContext.Products
                .AsNoTracking()
                .Where(p => p.DeletedAt == null && p.IsActive && p.DiscountPercentage > 0);

            var totalCount = await query.CountAsync(ct);
            if (totalCount == 0)
            {
                return (new List<Product>(), 0);
            }

            var items = await query
                .OrderByDescending(p => p.UpdatedAt)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .Include(p => p.Category)
                .Include(p => p.ProductImages.Where(img => img.DeletedAt == null))
                .ToListAsync(ct);

            return (items, totalCount);
        }

        public async Task<Product?> GetProductByIdAsync(Guid productId, CancellationToken ct = default)
        {
            // Read-only aggregate for the product-details page. Everything the handler needs to
            // build the colour/size selector, the colour-aware gallery and the stock limits is
            // loaded in one query. Soft-deleted Category/Design/Image/Variant/Inventory/Color rows
            // are already removed by the global query filters.
            return await _dbContext.Products
                .AsNoTracking()
                .Where(p => p.Id == productId && p.DeletedAt == null && p.IsActive)
                .Include(p => p.Category)
                .Include(p => p.ProductDesigns)
                    .ThenInclude(pd => pd.Design)
                .Include(p => p.ProductImages)
                    .ThenInclude(img => img.Color)
                .Include(p => p.Variants)
                    .ThenInclude(v => v.Color)
                .Include(p => p.Variants)
                    .ThenInclude(v => v.Inventory)
                .FirstOrDefaultAsync(ct);
        }

        public async Task<(List<Product> Items, int TotalCount)> SearchProductsAsync(string searchTerm, int pageIndex, int pageSize, CancellationToken ct = default)
        {
            var query = _dbContext.Products
                .AsNoTracking()
                .Where(p => p.DeletedAt == null && p.IsActive);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim().ToLower();
                query = query.Where(p => p.Name.ToLower().Contains(term) || (p.Description != null && p.Description.ToLower().Contains(term)));
            }

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .Include(p => p.Category)
                .Include(p => p.ProductImages.Where(img => img.DeletedAt == null))
                .OrderByDescending(p => p.CreatedAt)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, totalCount);
        }

        public async Task<(List<Category> Items, int TotalCount)> GetCategoriesAsync(int pageIndex, int pageSize, CancellationToken ct = default)
        {
            var query = _dbContext.Categories
                .AsNoTracking()
                .Where(c => c.DeletedAt == null && c.IsActive);

            var totalCount = await query.CountAsync(ct);
            if (totalCount == 0)
            {
                return (new List<Category>(), 0);
            }

            var items = await query
                .OrderByDescending(c => c.SortOrder)
                .ThenByDescending(c => c.UpdatedAt)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, totalCount);
        }
    }
}
