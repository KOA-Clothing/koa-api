using Domain.Entities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces.Repositories
{
    public interface IProductVariantRepository
    {
        Task<(IReadOnlyList<ProductVariant> Items, int TotalCount)> GetPagedAsync(int pageIndex, int pageSize, string search, CancellationToken ct = default);
        Task<ProductVariant?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<ProductVariant?> UpdateAsync(ProductVariant variant, CancellationToken ct = default);
        Task<ProductVariant?> DeleteAsync(ProductVariant variant, CancellationToken ct = default);
        Task<ProductVariant?> CreateAsync(ProductVariant variant, CancellationToken ct = default);
        Task<bool> IsVariantExist(Guid productId, Guid colorId, ClothingSize size, CancellationToken ct = default);
    }
}
