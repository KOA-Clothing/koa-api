using Domain.Entities;
using Domain.Interfaces.Repositories;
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

        public async Task<Category?> CreateAsyc(Category category, CancellationToken ct = default)
        {
            var cat = await _dbContext.Categories.AddAsync(category, ct);
            await _dbContext.SaveChangesAsync(ct);
            return cat.Entity;
        }

        public async Task<(IReadOnlyList<Category> Items, int TotalCount)> GetPagedAsync(int pageIndex, int pageSize, string search, CancellationToken ct = default)
        {
            var query = _dbContext.Categories.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(c => c.Name.Contains(search) || c.Description.Contains(search));
            }

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderBy(c => c.SortOrder)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, totalCount);
        }
    }
}
