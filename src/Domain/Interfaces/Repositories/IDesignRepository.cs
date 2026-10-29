using Domain.Entities;
using Domain.Models;
using Domain.Models.Filters;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces.Repositories
{
    public interface IDesignRepository
    {
        Task<(IReadOnlyList<Design> Items, int TotalCount)> GetPagedAsync(int pageIndex, int pageSize, string search, DesignFilter filter, CancellationToken ct = default);
        Task<Design?> CreateAsync(Design design, CancellationToken ct = default);
        Task<Design?> GetByIdAsync(Guid designId, CancellationToken ct = default);
        Task<Design?> UpdateAsync(Design design, CancellationToken ct = default);
        Task<Design?> DeleteAsync(Design design, CancellationToken ct = default);
        Task<List<Design>> GetAllActive(CancellationToken ct = default);
    }
}
