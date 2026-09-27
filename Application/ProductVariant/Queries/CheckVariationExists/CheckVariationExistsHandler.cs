using Domain.Behaviors;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.ProductVariant.Queries.CheckVariationExists
{
    public class CheckVariationExistsHandler : IRequestHandler<CheckVariationExistsQuery, Result<CheckVariationExistsResponse>>
    {
        private readonly IUserContext _userContext;
        private readonly IProductVariantRepository _productVariantRepository;
        public CheckVariationExistsHandler(
            IUserContext userContext,
            IProductVariantRepository productVariantRepository
            )
        {
            _userContext = userContext;
            _productVariantRepository = productVariantRepository;
        }

        public async Task<Result<CheckVariationExistsResponse>> Handle(CheckVariationExistsQuery request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<CheckVariationExistsResponse>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var existingVariant = await _productVariantRepository.GetByParamsAsync(request.ProductId, request.ColorId, request.Size, ct);
            if (existingVariant == null)
            {
                return Result<CheckVariationExistsResponse>.Success(new CheckVariationExistsResponse
                {
                    IsExist = false,
                    Variant = null
                });
            }

            return Result<CheckVariationExistsResponse>.Success(new CheckVariationExistsResponse
            {
                IsExist = true,
                Variant = new ProductVariantDto
                {
                    Id = existingVariant.Id,
                    ProductId = existingVariant.ProductId,
                    Sku = existingVariant.Sku,
                    Color = new ColorDto
                    {
                        Id = existingVariant.Color.Id,
                        Name = existingVariant.Color.Name,
                        HexCode = existingVariant.Color.HexCode,
                        SwatchImageUrl = existingVariant.Color.SwatchImageUrl,
                        IsActive = existingVariant.Color.IsActive,
                        CreatedAt = existingVariant.Color.CreatedAt,
                        UpdatedAt = existingVariant.Color.UpdatedAt
                    },
                    IsActive = existingVariant.IsActive,
                    Size = existingVariant.Size,
                    CreatedAt = existingVariant.CreatedAt,
                    UpdatedAt = existingVariant.UpdatedAt
                }
            });
        }
    }
}
