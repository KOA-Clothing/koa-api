using Domain.Entities;
using Domain.Interfaces.Repositories;
using Domain.Models;
using Domain.Models.Filters;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class DesignRepository : IDesignRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public DesignRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Design?> CreateAsync(Design design, CancellationToken ct = default)
        {
            design.CreatedAt = DateTimeOffset.UtcNow;
            var des = await _dbContext.Designs.AddAsync(design, ct);
            await _dbContext.SaveChangesAsync(ct);
            return des.Entity;
        }

        public async Task<Design?> DeleteAsync(Design design, CancellationToken ct = default)
        {
            // After implementing Products table
            // check if any product is active under this category, if yes then refuse to delete
            design.DeletedAt = DateTimeOffset.UtcNow;

            _dbContext.Designs.Update(design);
            await _dbContext.SaveChangesAsync(ct);
            return design;
        }

        public async Task<Design?> GetByIdAsync(Guid designId, CancellationToken ct = default)
        {
            return await _dbContext.Designs.FirstOrDefaultAsync(d => d.Id == designId && d.DeletedAt == null, ct);
        }

        public async Task<(IReadOnlyList<Design> Items, int TotalCount)> GetPagedAsync(int pageIndex, int pageSize, string search, DesignFilter filter, CancellationToken ct = default)
        {
            var query = _dbContext.Designs.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var searchLower = search.Trim().ToLower();

                query = query.Where(c =>
                    c.Name.ToLower().Contains(searchLower) ||
                    (c.Description != null && c.Description.ToLower().Contains(searchLower))
                );
            }

            if (filter.DesignId.HasValue)
            {
                var designId = filter.DesignId.Value;
                query = query.Where(p => p.Id == designId);
            }

            if (filter.IsActive.HasValue)
            {
                var isActive = filter.IsActive.Value;
                query = query.Where(p => p.IsActive == isActive);
            }

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderBy(c => c.Name)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, totalCount);
        }

        public async Task<List<Design>> GetAllActive(CancellationToken ct = default)
        {
            return await _dbContext.Designs
                .Where(c => c.DeletedAt == null && c.IsActive)
                .ToListAsync(ct);
        }

        public async Task<Design?> UpdateAsync(Design design, CancellationToken ct = default)
        {
            design.UpdatedAt = DateTimeOffset.UtcNow;

            _dbContext.Designs.Update(design);
            await _dbContext.SaveChangesAsync(ct);
            return design;
        }
    }
}
