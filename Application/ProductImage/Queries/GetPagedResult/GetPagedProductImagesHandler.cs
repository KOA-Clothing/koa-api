using Domain.Behaviors;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using Infrastructure.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.ProductImage.Queries.GetPagedResult
{
    public class GetPagedProductImagesHandler : IRequestHandler<GetPagedProductImagesQuery, Result<PaginatedData<ProductImageCollectionDto>>>
    {
        private readonly IUserContext _userContext;
        private readonly IProductImageRepository _productImageRepository;

        public GetPagedProductImagesHandler(
            IUserContext userContext,
            IProductImageRepository productImageRepository
            )
        {
            _userContext = userContext;
            _productImageRepository = productImageRepository;
        }

        public async Task<Result<PaginatedData<ProductImageCollectionDto>>> Handle(GetPagedProductImagesQuery request, CancellationToken cancellationToken)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<PaginatedData<ProductImageCollectionDto>>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var (products, totalCount) = await _productImageRepository.GetPagedAsync(request.PageIndex, request.PageSize, request.search, cancellationToken);
            var productImagesList = products.Select(p => new ProductImageCollectionDto
            {
                Id = p.Id,
                Name = p.Name,
                Images = p.ProductImages.Select(pi => new ProductImageDto
                {
                    Id = pi.Id,
                    ProductId = pi.ProductId,
                    Color = pi.Color != null ? new ColorDto
                    {
                        Id = pi.Color.Id,
                        Name = pi.Color.Name,
                        HexCode = pi.Color.HexCode,
                        SwatchImageUrl = pi.Color.SwatchImageUrl,
                        IsActive = pi.Color.IsActive,
                        CreatedAt = pi.Color.CreatedAt,
                        UpdatedAt = pi.Color.UpdatedAt
                    } : null!, // Handling nullable color
                    ImageUrl = pi.ImageUrl,
                    AltText = pi.AltText,
                    IsPrimary = pi.IsPrimary,
                    CreatedAt = pi.CreatedAt,
                    UpdatedAt = pi.UpdatedAt
                }).ToList()
            }).ToList();

            var paginatedData = new PaginatedData<ProductImageCollectionDto>(productImagesList, totalCount, request.PageIndex, request.PageSize);

            return Result<PaginatedData<ProductImageCollectionDto>>.Success(paginatedData);
        }
    }
}
