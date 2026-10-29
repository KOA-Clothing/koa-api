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
    public class GetPagedProductImagesTableDataHandler : IRequestHandler<GetPagedProductImagesTableDataQuery, Result<PaginatedData<ProductImageTableDetailsDto>>>
    {
        private readonly IUserContext _userContext;
        private readonly IProductImageRepository _productImageRepository;

        public GetPagedProductImagesTableDataHandler(
            IUserContext userContext,
            IProductImageRepository productImageRepository
            )
        {
            _userContext = userContext;
            _productImageRepository = productImageRepository;
        }

        public async Task<Result<PaginatedData<ProductImageTableDetailsDto>>> Handle(GetPagedProductImagesTableDataQuery request, CancellationToken cancellationToken)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<PaginatedData<ProductImageTableDetailsDto>>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var (tableData, totalCount) = await _productImageRepository.GetPagedAsync(request.PageIndex, request.PageSize, request.search, cancellationToken);

            var productImagesList = tableData.Select(p =>
            {
                // Extract distinct colors assigned via Variants
                var variantColors = p.Variants
                    .Where(v => v.Color != null)
                    .Select(v => v.Color!);

                // Extract distinct colors assigned via Product Images
                var imageColors = p.ProductImages
                    .Where(pi => pi.Color != null)
                    .Select(pi => pi.Color!);

                // Combine and deduplicate colors by Color ID
                var distinctColors = variantColors
                    .Concat(imageColors)
                    .GroupBy(c => c.Id)
                    .Select(g => g.First())
                    .Select(c => new ColorDto
                    {
                        Id = c.Id,
                        Name = c.Name,
                        HexCode = c.HexCode,
                        SwatchImageUrl = c.SwatchImageUrl,
                        IsActive = c.IsActive,
                        CreatedAt = c.CreatedAt,
                        UpdatedAt = c.UpdatedAt
                    })
                    .ToList();

                return new ProductImageTableDetailsDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    TotalImages = p.ProductImages.Count,
                    TotalVariants = p.Variants.Count,
                    AvailableColors = distinctColors
                };
            }).ToList();

            var paginatedData = new PaginatedData<ProductImageTableDetailsDto>(
                productImagesList,
                totalCount,
                request.PageIndex,
                request.PageSize
            );

            return Result<PaginatedData<ProductImageTableDetailsDto>>.Success(paginatedData);
        }
    }
}
