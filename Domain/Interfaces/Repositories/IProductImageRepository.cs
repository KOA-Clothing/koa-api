using Domain.Entities;
using Domain.Models.Filters;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces.Repositories
{
    public interface IProductImageRepository
    {
        Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedAsync(int pageIndex, int pageSize, string search, CancellationToken ct = default);
        Task<(int TotalImageCount, int ColorAssignedImageCount)> GetCountAsync(Guid productId, Guid? colorId, CancellationToken ct = default);
        Task<ProductImage?> CreateAsync(ProductImage productImage, CancellationToken ct = default);
        Task<int> GetMaxAllowedImagesAsync(Guid productId, CancellationToken ct = default);
        Task<List<ProductImage>> GetImagesByProductIdAsync(Guid productId, CancellationToken ct = default);
        Task<ProductImage?> GetPrimaryImageAsync(Guid productId, CancellationToken ct = default);
        Task<ProductImage?> GetByIdAsync(Guid productId, Guid imageId, CancellationToken ct = default);
        Task<ProductImage?> UpdateAsync(ProductImage updated, CancellationToken ct = default);
        Task<ProductImage?> DeleteAsync(ProductImage deleted, CancellationToken ct = default);
    }
}
