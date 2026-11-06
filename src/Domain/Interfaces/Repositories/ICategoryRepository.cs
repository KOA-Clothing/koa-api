using Domain.Entities;
using Domain.Models;
using Domain.Models.Filters;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces.Repositories
{
    public interface ICategoryRepository
    {
        Task<(IReadOnlyList<Category> Items, int TotalCount)> GetPagedAsync(int pageIndex, int pageSize, string search, CategoryFilter filter, CancellationToken ct = default);
        Task<Category?> CreateAsync(Category category, CancellationToken ct = default);
        Task<Category?> GetByIdAsync(Guid categoryId, CancellationToken ct = default);
        Task<Category?> UpdateAsync(Category category, CancellationToken ct = default);
        Task<Category?> DeleteAsync(Category category, CancellationToken ct = default);
        Task<List<Category>> GetAllActive(CancellationToken ct = default);
        Task<bool> IsAssociatedWithNonDeletedProducts(Category category, CancellationToken ct = default);
    }
}
