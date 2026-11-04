using Domain.Behaviors;
using Domain.Interfaces.Repositories;
using Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Application.Catalogue.Queries.SearchProducts
{
    public class SearchProductsHandler : IRequestHandler<SearchProductsQuery, Result<PaginatedData<ProductCardDto>>>
    {
        private readonly ICatalogueRepository _catalogueRepository;
        public SearchProductsHandler(ICatalogueRepository catalogueRepository)
        {
            _catalogueRepository = catalogueRepository;
        }

        public async Task<Result<PaginatedData<ProductCardDto>>> Handle(SearchProductsQuery request, CancellationToken cancellationToken)
        {
            var (products, totalCount) = await _catalogueRepository.SearchProductsAsync(request.searchTerm, request.pageIndex, request.pageSize, cancellationToken);
            var dtos = products.Select(pl => new ProductCardDto
            {
                Id = pl.Id,
                Name = pl.Name,
                CoverImageUrl = (pl.ProductImages.FirstOrDefault(img => img.IsPrimary)
                              ?? pl.ProductImages.FirstOrDefault())?.ImageUrl,
                DiscountPercentage = pl.DiscountPercentage,
                IsFeatured = pl.IsFeatured,
                SellingPrice = pl.SellingPrice,
                Status = pl.Status,
                Category = pl.Category == null ? null! : new CategoryDto
                {
                    Id = pl.Category.Id,
                    Name = pl.Category.Name,
                    Description = pl.Category.Description,
                    SizeGuideUrl = pl.Category.SizeGuideUrl,
                    IsActive = pl.Category.IsActive,
                    SortOrder = pl.Category.SortOrder,
                    CreatedAt = pl.Category.CreatedAt,
                    UpdatedAt = pl.Category.UpdatedAt
                },
                CreatedAt = pl.CreatedAt,
                UpdatedAt = pl.UpdatedAt
            }).ToList();

            var paginatedData = new PaginatedData<ProductCardDto>(dtos, totalCount, request.pageIndex, request.pageSize);

            return Result<PaginatedData<ProductCardDto>>.Success(paginatedData);
        }
    }
}
