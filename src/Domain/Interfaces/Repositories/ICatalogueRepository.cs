using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces.Repositories
{
    public interface ICatalogueRepository
    {
        Task<List<Collection>> GetAllCollectionsAsync(CancellationToken ct = default);
        Task<List<Product>> GetCollectionItems(Guid collectionId, CancellationToken ct = default);
        Task<(List<Product> Items, int TotalCount)> SearchProductsAsync(string searchTerm, int pageIndex, int pageSize, CancellationToken ct = default);
        Task<Product?> GetProductByIdAsync(Guid productId, CancellationToken ct = default);
    }
}
