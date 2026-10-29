using Domain.Behaviors;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.ProductImage.Queries.GetImagesById
{
    public class GetProductImagesByProductIdHandler : IRequestHandler<GetProductImagesByProductIdQuery, Result<ProductImagesCollectionDto>>
    {
        private readonly IUserContext _userContext;
        private readonly IProductImageRepository _productImageRepository;
        private readonly IProductRepository _productRepository;

        public GetProductImagesByProductIdHandler(
            IUserContext userContext,
            IProductImageRepository productImageRepository,
            IProductRepository productRepository
            )
        {
            _userContext = userContext;
            _productImageRepository = productImageRepository;
            _productRepository = productRepository;
        }

        public async Task<Result<ProductImagesCollectionDto>> Handle(GetProductImagesByProductIdQuery request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<ProductImagesCollectionDto>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var product = await _productRepository.GetByIdAsync(request.ProductId, ct);
            if(product == null)
            {
                return Result<ProductImagesCollectionDto>.Failure("Product not found.", ErrorCodes.NotFound);
            }

            var images = await _productImageRepository.GetImagesByProductIdAsync(request.ProductId, ct);

            var responseDto = new ProductImagesCollectionDto
            {
                Id = product.Id,
                Name = product.Name,
                Images = images.Select(i => new ProductImageDto
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    AltText = i.AltText,
                    ImageUrl = i.ImageUrl,
                    IsPrimary = i.IsPrimary,
                    CreatedAt = i.CreatedAt,
                    UpdatedAt = i.UpdatedAt,
                    Color = i.Color == null ? null : new ColorDto
                    {
                        Id = i.Color.Id,
                        Name = i.Color.Name,
                        HexCode = i.Color.HexCode,
                        SwatchImageUrl = i.Color.SwatchImageUrl,
                        IsActive = i.Color.IsActive,
                        CreatedAt = i.Color.CreatedAt,
                        UpdatedAt = i.Color.UpdatedAt
                    }
                }).ToList() // Fixed CS0266: Evaluates IEnumerable to List
            };

            return Result<ProductImagesCollectionDto>.Success(responseDto); // Fixed type parameter
        }
    }
}
