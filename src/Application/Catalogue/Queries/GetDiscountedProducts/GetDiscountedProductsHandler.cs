using Domain.Behaviors;
using Domain.Interfaces.Repositories;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Catalogue.Queries.GetDiscountedProducts
{
    public class GetDiscountedProductsHandler : IRequestHandler<GetDiscountedProductsQuery, Result<PaginatedData<ProductCardDto>>>
    {
        private readonly ICatalogueRepository _catalogueRepository;
        public GetDiscountedProductsHandler(
            ICatalogueRepository catalogueRepository
            )
        {
            _catalogueRepository = catalogueRepository;
        }

        public async Task<Result<PaginatedData<ProductCardDto>>> Handle(GetDiscountedProductsQuery request, CancellationToken cancellationToken)
        {
            var (products, totalCount) = await _catalogueRepository.GetDiscountedProductsAsync(request.pageIndex, request.pageSize, cancellationToken);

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
