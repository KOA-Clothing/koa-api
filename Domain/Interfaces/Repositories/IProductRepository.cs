using Domain.Entities;
using Domain.Models.Filters;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces.Repositories
{
    public interface IProductRepository
    {
        Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedAsync(int pageIndex, int pageSize, string search, ProductFilter filter, CancellationToken ct = default);
        Task<Product?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<List<Product>> GetAllByCategoryIdAsync(Guid categoryId, CancellationToken ct = default);
        Task<Product?> UpdateAsync(Product product, CancellationToken ct = default);
        Task<Product?> DeleteAsync(Product product, CancellationToken ct = default);
        Task<Product?> CreateAsync(Product product, CancellationToken ct = default);
        Task<bool> LinkDesignAsync(Guid productId, Guid designId, CancellationToken ct = default);
        Task<bool> IsDesignLinkedAsync(Guid productId, Guid designId, CancellationToken ct = default);
        Task<bool> UnlinkDesignAsync(Guid productId, Guid designId, CancellationToken ct = default);
    }
}
