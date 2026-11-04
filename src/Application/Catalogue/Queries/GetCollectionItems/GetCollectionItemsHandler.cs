using Domain.Behaviors;
using Domain.Interfaces.Repositories;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Catalogue.Queries.GetCollectionItems
{
    public class GetCollectionItemsHandler : IRequestHandler<GetCollectionItemsQuery, Result<List<ProductCardDto>>>
    {
        private readonly ICatalogueRepository _catalogueRepository;
        public GetCollectionItemsHandler(ICatalogueRepository catalogueRepository)
        {
            _catalogueRepository = catalogueRepository;
        }

        public async Task<Result<List<ProductCardDto>>> Handle(GetCollectionItemsQuery request, CancellationToken ct)
        {
            var items = await _catalogueRepository.GetCollectionItems(request.collectionId, ct);
            var dtos = items.Select(i => new ProductCardDto
            {
                Id = i.Id,
                Name = i.Name,
                CoverImageUrl = (i.ProductImages.FirstOrDefault(img => img.IsPrimary)
                              ?? i.ProductImages.FirstOrDefault())?.ImageUrl,
                DiscountPercentage = i.DiscountPercentage,
                IsFeatured = i.IsFeatured,
                SellingPrice = i.SellingPrice,
                Status = i.Status,
                Category = i.Category == null ? null! : new CategoryDto
                {
                    Id = i.Category.Id,
                    Name = i.Category.Name,
                    Description = i.Category.Description,
                    SizeGuideUrl = i.Category.SizeGuideUrl,
                    IsActive = i.Category.IsActive,
                    SortOrder = i.Category.SortOrder,
                    CreatedAt = i.Category.CreatedAt,
                    UpdatedAt = i.Category.UpdatedAt
                },
                CreatedAt = i.CreatedAt,
                UpdatedAt = i.UpdatedAt
            }).ToList();

            return Result<List<ProductCardDto>>.Success(dtos);
        }
    }
}
