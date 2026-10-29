using Amazon.Runtime.Internal;
using Domain.Entities;
using Domain.Interfaces.Repositories;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Infrastructure.Repositories
{
    public class CollectionRepository : ICollectionRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public CollectionRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ProductCollection?> AddItemToCollectionAsync(Guid collectionId, Guid productId, CancellationToken ct = default)
        {
            var productCollection = await _dbContext.ProductCollections
                .FirstOrDefaultAsync(pc => pc.CollectionId == collectionId && pc.ProductId == productId, ct);

            if (productCollection != null)
            {
                return productCollection;
            }

            productCollection = new ProductCollection
            {
                Id = Guid.NewGuid(),
                CollectionId = collectionId,
                ProductId = productId,
                CreatedAt = DateTimeOffset.UtcNow
            };

            await _dbContext.ProductCollections.AddAsync(productCollection, ct);
            await _dbContext.SaveChangesAsync(ct);

            return productCollection;
        }

        public async Task<Collection?> CreateAsync(Collection collection, CancellationToken ct = default)
        {
            collection.CreatedAt = DateTimeOffset.UtcNow;
            var col = await _dbContext.Collections.AddAsync(collection, ct);
            await _dbContext.SaveChangesAsync(ct);
            return col.Entity;
        }

        public async Task<Collection?> DeleteCollectionAsync(Guid collectionId, CancellationToken ct = default)
        {
            var collection = await _dbContext.Collections
                .Include(c => c.ProductCollections)
                .FirstOrDefaultAsync(c => c.Id == collectionId, ct);

            if (collection == null)
            {
                return null;
            }

            _dbContext.ProductCollections.RemoveRange(collection.ProductCollections);
            _dbContext.Collections.Remove(collection);
            await _dbContext.SaveChangesAsync(ct);

            return collection;
        }

        public async Task<Product?> DeleteItemAsync(Guid collectionId, Guid productId, CancellationToken ct = default)
        {
            var productCollection = await _dbContext.ProductCollections
                .Include(pc => pc.Product)
                .FirstOrDefaultAsync(
                    pc => pc.CollectionId == collectionId && pc.ProductId == productId,
                    ct
                );

            if (productCollection == null)
            {
                return null;
            }

            Product product = productCollection.Product;

            _dbContext.ProductCollections.Remove(productCollection);
            await _dbContext.SaveChangesAsync(ct);

            return product;
        }

        public async Task<(IReadOnlyList<Collection> Items, int TotalCount)> GetPagedAsync(int pageIndex, int pageSize, string search, CancellationToken ct = default)
        {
            var query = _dbContext.Collections.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var searchLower = search.Trim().ToLower();

                query = query.Where(c =>
                    c.Name.ToLower().Contains(searchLower) ||
                    (c.Description != null && c.Description.ToLower().Contains(searchLower))
                );
            }

            var totalCount = await query.CountAsync(ct);

            // Collections have no sort-order column, so newest-first is the
            // natural admin ordering — a collection just created is the one
            // being looked for. The global soft-delete query filter in
            // ApplicationDbContext already excludes DeletedAt != null rows.
            var items = await query
                .OrderByDescending(c => c.CreatedAt)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, totalCount);
        }

        public async Task<Collection?> GetByIdAsync(Guid collectionId, CancellationToken ct = default)
        {
            return await _dbContext.Collections.FirstOrDefaultAsync(c => c.Id == collectionId && c.DeletedAt == null, ct);
        }

        public async Task<List<ProductCollection>> GetCollectionItemsAsync(Guid collectionId, CancellationToken ct = default)
        {
            return await _dbContext.ProductCollections
                .AsNoTracking()
                .Where(pc => pc.CollectionId == collectionId && pc.Product.DeletedAt == null)
                .Include(pc => pc.Product)
                    .ThenInclude(p => p.Category)
                .Include(pc => pc.Product)
                    .ThenInclude(p => p.ProductDesigns)
                        .ThenInclude(pd => pd.Design)
                .ToListAsync(ct);
        }

        public async Task<Product?> GetItemById(Guid collectionId, Guid productId, CancellationToken ct = default)
        {
            return await _dbContext.ProductCollections
                .Where(p => p.CollectionId == collectionId && p.ProductId == productId)
                .Select(p => p.Product)
                .FirstOrDefaultAsync(ct);
        }

        public async Task<Collection?> UpdateAsync(Collection collection, CancellationToken ct = default)
        {
            collection.UpdatedAt = DateTimeOffset.UtcNow;
            _dbContext.Collections.Update(collection);
            await _dbContext.SaveChangesAsync(ct);
            return collection;
        }

        public async Task<int> GetItemCountAsync(Guid collectionId, CancellationToken ct = default)
        {
            // Same predicate as `GetCollectionItemsAsync`: a soft-deleted product
            // is still linked in `ProductCollections`, but it never appears in
            // the list this count is shown next to.
            return await _dbContext.ProductCollections
                .CountAsync(pc => pc.CollectionId == collectionId && pc.Product.DeletedAt == null, ct);
        }
    }
}
