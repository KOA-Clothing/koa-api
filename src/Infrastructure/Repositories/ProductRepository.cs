using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models.Filters;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IStorageService _storageService;

        public ProductRepository(
            ApplicationDbContext dbContext,
            IStorageService storageService
            )
        {
            _dbContext = dbContext;
            _storageService = storageService;
        }

        public async Task<Product?> CreateAsync(Product product, CancellationToken ct = default)
        {
            product.CreatedAt = DateTimeOffset.UtcNow;

            var prod = await _dbContext.Products.AddAsync(product, ct);
            await _dbContext.SaveChangesAsync(ct);
            await prod.Reference(p => p.Category).LoadAsync(ct);

            return prod.Entity;
        }

        public async Task<Product?> DeleteAsync(Product product, CancellationToken ct = default)
        {
            var now = DateTimeOffset.UtcNow;

            // delete base product
            product.DeletedAt = now;
            _dbContext.Products.Update(product);

            var variants = await _dbContext.ProductVariants
                .Where(pv => pv.ProductId == product.Id && pv.DeletedAt == null)
                .ToListAsync(ct);

            // delete product variants
            foreach (var variant in variants)
            {
                variant.DeletedAt = now;
            }

            // delete product images
            var productImages = await _dbContext.ProductImages
                .Where(pi => pi.ProductId == product.Id && pi.DeletedAt == null)
                .ToListAsync(ct);

            foreach (var image in productImages)
            {
                image.DeletedAt = now;
                await _storageService.DeleteImageAsync(image.ImageUrl);
            }

            // delete product designs
            var productDesigns = await _dbContext.ProductDesigns
                .Where(pd => pd.ProductId == product.Id)
                .ToListAsync(ct);

            foreach (var design in productDesigns)
            {
                _dbContext.ProductDesigns.Remove(design);
            }

            await _dbContext.SaveChangesAsync(ct);
            return product;
        }

        public async Task<Product?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            return await _dbContext.Products.FirstOrDefaultAsync(p => p.Id == id && p.DeletedAt == null, ct);
        }

        public async Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedAsync(int pageIndex, int pageSize, string search, ProductFilter filter, CancellationToken ct = default)
        {
            var query = _dbContext.Products.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var searchLower = search.Trim().ToLower();

                query = query.Where(c =>
                    c.Name.ToLower().Contains(searchLower) ||
                    (c.Description != null && c.Description.ToLower().Contains(searchLower)) ||
                    (c.MetaTitle != null && c.MetaTitle.ToLower().Contains(searchLower)) ||
                    (c.MetaDescription != null && c.MetaDescription.ToLower().Contains(searchLower))
                );
            }

            if (filter.ProductId.HasValue)
            {
                var productId = filter.ProductId.Value;
                query = query.Where(p => p.Id == productId);
            }

            if (filter.Gender.HasValue)
            {
                var gender = filter.Gender.Value;
                query = query.Where(p => p.Gender == gender);
            }

            if (filter.AgeGroup.HasValue)
            {
                var ageGroup = filter.AgeGroup.Value;
                query = query.Where(p => p.AgeGroup == ageGroup);
            }

            if (filter.Status.HasValue)
            {
                var status = filter.Status.Value;
                query = query.Where(p => p.Status == status);
            }

            if (filter.IsActive.HasValue)
            {
                var isActive = filter.IsActive.Value;
                query = query.Where(p => p.IsActive == isActive);
            }

            if (filter.IsFeatured.HasValue)
            {
                var isFeatured = filter.IsFeatured.Value;
                query = query.Where(p => p.IsFeatured == isFeatured);
            }

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .Include(c => c.Category)
                .Include(c => c.ProductDesigns)
                    .ThenInclude(pd => pd.Design)
                .OrderBy(c => c.Name)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, totalCount);
        }

        public async Task<Product?> UpdateAsync(Product product, CancellationToken ct = default)
        {
            product.UpdatedAt = DateTimeOffset.UtcNow;

            _dbContext.Products.Update(product);
            await _dbContext.SaveChangesAsync(ct);

            await _dbContext.Entry(product)
                .Reference(p => p.Category)
                .LoadAsync(ct);

            return product;
        }

        public async Task<bool> LinkDesignAsync(Guid productId, Guid designId, CancellationToken ct = default)
        {
            var exists = await _dbContext.ProductDesigns
                .AnyAsync(pd => pd.ProductId == productId && 
                    pd.DesignId == designId, ct);

            if (exists)
            {
                return false;
            }

            var productDesign = new ProductDesign
            {
                Id = Guid.NewGuid(),
                ProductId = productId,
                DesignId = designId,
                CreatedAt = DateTimeOffset.UtcNow,
            };

            _dbContext.ProductDesigns.Add(productDesign);

            var rowsAffected = await _dbContext.SaveChangesAsync(ct);
            return rowsAffected > 0;
        }

        public async Task<bool> IsDesignLinkedAsync(Guid productId, Guid designId, CancellationToken ct = default)
        {
            return await _dbContext.ProductDesigns
                .AnyAsync(pd => pd.ProductId == productId
                             && pd.DesignId == designId, ct);
        }

        public async Task<bool> UnlinkDesignAsync(Guid productId, Guid designId, CancellationToken ct = default)
        {
            var productDesign = await _dbContext.ProductDesigns
                .FirstOrDefaultAsync(pd => pd.ProductId == productId && 
                    pd.DesignId == designId, ct);

            if (productDesign == null)
            {
                return false;
            }

            // Hard delete the mapping record
            _dbContext.ProductDesigns.Remove(productDesign);

            var rowsAffected = await _dbContext.SaveChangesAsync(ct);
            return rowsAffected > 0;
        }

        public async Task<List<Product>> GetAllByCategoryIdAsync(Guid categoryId, CancellationToken ct = default)
        {
            return await _dbContext.Products
                .Include(p => p.Category)
                .Where(p => p.CategoryId == categoryId)
                .ToListAsync(ct);
        }
    }
}
