using Domain.Entities;
using Domain.Interfaces.Repositories;
using Domain.Models.Filters;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public CategoryRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Category?> CreateAsync(Category category, CancellationToken ct = default)
        {
            category.CreatedAt = DateTimeOffset.UtcNow;
            var cat = await _dbContext.Categories.AddAsync(category, ct);
            await _dbContext.SaveChangesAsync(ct);
            return cat.Entity;
        }

        public async Task<Category?> GetByIdAsync(Guid categoryId, CancellationToken ct = default)
        {
            return await _dbContext.Categories.FirstOrDefaultAsync(c => c.Id == categoryId && c.DeletedAt == null, ct);
        }

        public async Task<(IReadOnlyList<Category> Items, int TotalCount)> GetPagedAsync(int pageIndex, int pageSize, string search, CategoryFilter filter, CancellationToken ct = default)
        {
            var query = _dbContext.Categories.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var searchLower = search.Trim().ToLower();

                query = query.Where(c =>
                    c.Name.ToLower().Contains(searchLower) ||
                    (c.Description != null && c.Description.ToLower().Contains(searchLower))
                );
            }

            if (filter.CategoryId.HasValue)
            {
                var categoryId = filter.CategoryId.Value;
                query = query.Where(p => p.Id == categoryId);
            }

            if (filter.IsActive.HasValue)
            {
                var isActive = filter.IsActive.Value;
                query = query.Where(p => p.IsActive == isActive);
            }

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderBy(c => c.SortOrder)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, totalCount);
        }

        public async Task<Category?> UpdateAsync(Category category, CancellationToken ct = default)
        {
            category.UpdatedAt = DateTimeOffset.UtcNow;

            _dbContext.Categories.Update(category);
            await _dbContext.SaveChangesAsync(ct);
            return category;
        }

        public async Task<Category?> DeleteAsync(Category category, CancellationToken ct = default)
        {
            // After implementing Products table
            // check if any product is active under this category, if yes then refuse to delete
            category.DeletedAt = DateTimeOffset.UtcNow;

            _dbContext.Categories.Update(category);
            await _dbContext.SaveChangesAsync(ct);
            return category;
        }

        public async Task<List<Category>> GetAllActive(CancellationToken ct = default)
        {
            return await _dbContext.Categories
                .Where(c => c.DeletedAt == null && c.IsActive)
                .ToListAsync(ct);
        }

        public async Task<bool> IsAssociatedWithNonDeletedProducts(Category category, CancellationToken ct = default)
        {
            return await _dbContext.Products
                .AnyAsync(p => p.CategoryId == category.Id && p.DeletedAt == null, ct);
        }
    }
}
