using Domain.Entities;
using Domain.Enums;
using Domain.Models.Filters;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces.Repositories
{
    public interface IProductVariantRepository
    {
        Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedAsync(int pageIndex, int pageSize, string search, ProductVariantFilter filter, CancellationToken ct = default);
        Task<ProductVariant?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<ProductVariant?> UpdateAsync(ProductVariant variant, CancellationToken ct = default);
        Task<ProductVariant?> DeleteAsync(ProductVariant variant, CancellationToken ct = default);
        Task<ProductVariant?> CreateAsync(ProductVariant variant, CancellationToken ct = default);
        Task<ProductVariant?> GetByParamsAsync(Guid productId, Guid colorId, ClothingSize size, CancellationToken ct = default);
        Task<ProductVariant?> GetBySkuAsync(string Sku, CancellationToken ty = default);
        Task<int> GetVariantCountAsync(Guid productId, CancellationToken ct = default);
        //Task<int> GetAssignedColorsCountAsync(Guid productId, CancellationToken ct = default);
        Task<List<Color>> GetRelatedColorsByProductIdAsync(Guid productId, CancellationToken ct = default);

    }
}
