using Domain.Behaviors;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace Application.ProductImage.Commands.ChangePrimaryImage
{
    public class ChangePrimaryImageHandler : IRequestHandler<ChangePrimaryImageCommand, Result<ProductImageDto>>
    {
        private readonly IUserContext _userContext;
        private readonly IProductImageRepository _productImageRepository;
        private readonly IProductRepository _productRepository;
        public ChangePrimaryImageHandler(
            IProductRepository productRepository,
            IUserContext userContext,
            IProductImageRepository productImageRepository
            )
        {
            _userContext = userContext;
            _productRepository = productRepository;
            _productImageRepository = productImageRepository;
        }

        public async Task<Result<ProductImageDto>> Handle(ChangePrimaryImageCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<ProductImageDto>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var product = await _productRepository.GetByIdAsync(request.ProductId, ct);
            if (product == null)
            {
                return Result<ProductImageDto>.Failure("Product not found.", ErrorCodes.NotFound);
            }

            var currentPrimary = await _productImageRepository.GetPrimaryImageAsync(product.Id, ct);
            var requestedPrimaryImage = await _productImageRepository.GetByIdAsync(product.Id, request.NewPrimaryImageId);
            if(requestedPrimaryImage == null)
            {
                return Result<ProductImageDto>.Failure("Product image not found.", ErrorCodes.NotFound);
            }

            if (currentPrimary != null)
            {
                currentPrimary.IsPrimary = false;
                await _productImageRepository.UpdateAsync(currentPrimary, ct);
            }

            requestedPrimaryImage.IsPrimary = true;
            var updated = await _productImageRepository.UpdateAsync(requestedPrimaryImage, ct);

            if(updated == null)
            {
                return Result<ProductImageDto>.Failure("Primary image changing failed.", ErrorCodes.OperationFailed);
            }

            return Result<ProductImageDto>.Success(new ProductImageDto
            {
                Id = updated.Id,
                ProductId = updated.ProductId,
                ImageUrl = updated.ImageUrl,
                AltText = updated.AltText,
                IsPrimary = updated.IsPrimary,
                CreatedAt = updated.CreatedAt,
                UpdatedAt = updated.UpdatedAt,
                Color = updated.Color == null ? null : new ColorDto
                {
                    Id = updated.Color.Id,
                    Name = updated.Color.Name,
                    HexCode = updated.Color.HexCode,
                    SwatchImageUrl = updated.Color.SwatchImageUrl,
                    IsActive = updated.Color.IsActive,
                    CreatedAt = updated.Color.CreatedAt,
                    UpdatedAt = updated.Color.UpdatedAt
                }
            });
        }
    }
}
