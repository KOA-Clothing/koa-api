using Domain.Behaviors;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Product.Queries.GetVariantRelatedColors
{
    public class GetVariantRelatedColorsHandler : IRequestHandler<GetVariantRelatedColorsQuery, Result<List<ColorDto>>>
    {
        private readonly IUserContext _userContext;
        private readonly IProductVariantRepository _productVariantRepository;
        private readonly IProductRepository _productRepository;
        public GetVariantRelatedColorsHandler(
            IUserContext userContext,
            IProductVariantRepository productVariantRepository,
            IProductRepository productRepository
            )
        {
            _userContext = userContext;
            _productVariantRepository = productVariantRepository;
            _productRepository = productRepository;
        }

        public async Task<Result<List<ColorDto>>> Handle(GetVariantRelatedColorsQuery request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<List<ColorDto>>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var product = await _productRepository.GetByIdAsync(request.ProductId, ct);
            if(product == null)
            {
                return Result<List<ColorDto>>.Failure("Product not found", ErrorCodes.NotFound);
            }

            var colors = await _productVariantRepository.GetRelatedColorsByProductIdAsync(request.ProductId, ct);

            var colorDtos = colors.Select(c => new ColorDto
            {
                Id = c.Id,
                Name = c.Name,
                HexCode = c.HexCode,
                SwatchImageUrl = c.SwatchImageUrl,
                IsActive = c.IsActive,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt
            }).ToList();

            return Result<List<ColorDto>>.Success(colorDtos);
        }
    }
}
