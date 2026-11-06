using Domain.Entities;
using Domain.Models.Filters;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces.Repositories
{
    public interface IColorRepository
    {
        Task<(IReadOnlyList<Color> Items, int TotalCount)> GetPagedAsync(int pageIndex, int pageSize, string search, ColorFilter filter, CancellationToken ct = default);
        Task<Color?> CreateAsync(Color color, CancellationToken ct = default);
        Task<Color?> GetByIdAsync(Guid colorId, CancellationToken ct = default);
        Task<Color?> UpdateAsync(Color color, CancellationToken ct = default);
        Task<Color?> DeleteAsync(Color color, CancellationToken ct = default);
        Task<List<Color>> GetAllActiveAsync(CancellationToken ct = default);
        Task<bool> IsAssociatedWithNonDeletedVariants(Color color, CancellationToken ct = default);
    }
}
