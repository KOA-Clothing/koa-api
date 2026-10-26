using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces.Repositories
{
    public interface ICollectionRepository
    {
        Task<Collection?> CreateAsync(Collection collection, CancellationToken ct = default);
        Task<Collection?> GetByIdAsync(Guid collectionId, CancellationToken ct = default);
        Task<(IReadOnlyList<Collection> Items, int TotalCount)> GetPagedAsync(int pageIndex, int pageSize, string search, CancellationToken ct = default);
        Task<List<ProductCollection>> GetCollectionItemsAsync(Guid collectionId, CancellationToken ct = default);
        Task<Product?> GetItemById(Guid collectionId, Guid productId, CancellationToken ct = default);
        Task<Collection?> UpdateAsync(Collection collection, CancellationToken ct = default);
        Task<Collection?> DeleteCollectionAsync(Guid collectionId, CancellationToken ct = default);
        Task<Product?> DeleteItemAsync(Guid collectionId, Guid productId, CancellationToken ct = default);
        Task<ProductCollection?> AddItemToCollectionAsync(Guid collectionId, Guid productId, CancellationToken ct = default);
        Task<int> GetItemCountAsync(Guid collectionId, CancellationToken ct = default);
    }
}
