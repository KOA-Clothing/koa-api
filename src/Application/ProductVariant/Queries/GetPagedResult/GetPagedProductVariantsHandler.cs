using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Application.ProductVariant.Queries.GetPagedResult
{
    public class GetPagedProductVariantsHandler : IRequestHandler<GetPagedProductVariantsQuery, Result<PaginatedData<ProductVariantsCollectionDto>>>
    {
        private readonly IUserContext _userContext;
        private readonly IProductVariantRepository _productVariantRepository;
        public GetPagedProductVariantsHandler(
            IUserContext userContext,
            IProductVariantRepository productVariantRepository
            )
        {
            _userContext = userContext;
            _productVariantRepository = productVariantRepository;
        }

        public async Task<Result<PaginatedData<ProductVariantsCollectionDto>>> Handle(GetPagedProductVariantsQuery request, CancellationToken cancellationToken)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<PaginatedData<ProductVariantsCollectionDto>>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var (products, totalCount) = await _productVariantRepository.GetPagedAsync(request.PageIndex, request.PageSize, request.search, request.filter, cancellationToken);

            var productVariantsList = products.Select(p => new ProductVariantsCollectionDto
            {
                Id = p.Id,
                Name = p.Name,
                Variants = p.Variants.Select(v => new ProductVariantDto
                {
                    Id = v.Id,
                    ProductId = v.ProductId,
                    Color = new ColorDto
                    {
                        Id = v.Color.Id,
                        Name = v.Color.Name,
                        HexCode = v.Color.HexCode,
                        SwatchImageUrl = v.Color.SwatchImageUrl,
                        IsActive = v.Color.IsActive,
                        CreatedAt = v.Color.CreatedAt,
                        UpdatedAt = v.Color.UpdatedAt
                    },
                    Size = v.Size,
                    Sku = v.Sku,
                    IsActive = v.IsActive,
                    CreatedAt = v.CreatedAt,
                    UpdatedAt = v.UpdatedAt
                }).ToList()
            }).ToList();

            var paginatedData = new PaginatedData<ProductVariantsCollectionDto>(productVariantsList, totalCount, request.PageIndex, request.PageSize);

            return Result<PaginatedData<ProductVariantsCollectionDto>>.Success(paginatedData);
        }
    }
}
