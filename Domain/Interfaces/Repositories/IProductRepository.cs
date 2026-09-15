using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces.Repositories
{
    public interface IProductRepository
    {
        Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedAsync(int pageIndex, int pageSize, string search, CancellationToken ct = default);
        Task<Product?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<Product?> UpdateAsync(Product product, CancellationToken ct = default);
        Task<Product?> DeleteAsync(Product product, CancellationToken ct = default);
        Task<Product?> CreateAsync(Product product, CancellationToken ct = default);
    }
}
