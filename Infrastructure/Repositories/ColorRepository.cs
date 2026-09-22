using Domain.Entities;
using Domain.Interfaces.Repositories;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class ColorRepository : IColorRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public ColorRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Color?> CreateAsync(Color color, CancellationToken ct = default)
        {
            color.CreatedAt = DateTimeOffset.UtcNow;
            var col = await _dbContext.Colors.AddAsync(color, ct);
            await _dbContext.SaveChangesAsync(ct);
            return col.Entity;
        }

        public async Task<Color?> DeleteAsync(Color color, CancellationToken ct = default)
        {
            // After implementing Products table
            // check if any product is active under this category, if yes then refuse to delete
            color.DeletedAt = DateTimeOffset.UtcNow;
            _dbContext.Colors.Update(color);
            await _dbContext.SaveChangesAsync(ct);
            return color;
        }

        public async Task<List<Color>> GetAllActiveAsync(CancellationToken ct = default)
        {
            return await _dbContext.Colors
                .Where(c => c.DeletedAt == null && c.IsActive)
                .ToListAsync(ct);
        }

        public async Task<Color?> GetByIdAsync(Guid colorId, CancellationToken ct = default)
        {
            return await _dbContext.Colors.FirstOrDefaultAsync(c => c.Id == colorId && c.DeletedAt == null, ct);
        }

        public async Task<(IReadOnlyList<Color> Items, int TotalCount)> GetPagedAsync(int pageIndex, int pageSize, string search, CancellationToken ct = default)
        {
            var query = _dbContext.Colors.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var searchLower = search.Trim().ToLower();

                query = query.Where(c =>
                    c.Name.ToLower().Contains(searchLower) ||
                    (c.HexCode != null && c.HexCode.ToLower().Contains(searchLower))
                );
            }

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderBy(c => c.Name)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, totalCount);
        }

        public async Task<Color?> UpdateAsync(Color color, CancellationToken ct = default)
        {
            color.UpdatedAt = DateTimeOffset.UtcNow;
            _dbContext.Colors.Update(color);
            await _dbContext.SaveChangesAsync(ct);
            return color;
        }
    }
}
