using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using Infrastructure.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Application.ProductImage.Commands.Create
{
    public class CreateProductImageHandler : IRequestHandler<CreateProductImageCommand, Result<ProductImageDto>>
    {
        private readonly IUserContext _userContext;
        private readonly IProductImageRepository _productImageRepository;
        private readonly IProductRepository _productRepository;
        private readonly IProductVariantRepository _productVariantRepository;
        private readonly IColorRepository _colorRepository;
        private readonly IAuditLogRepository _auditLogRepository;

        public CreateProductImageHandler(
            IUserContext userContext,
            IProductImageRepository productImageRepository,
            IProductRepository productRepository,
            IColorRepository colorRepository,
            IAuditLogRepository auditLogRepository,
            IProductVariantRepository productVariantRepository
            )
        {
            _userContext = userContext;
            _productImageRepository = productImageRepository;
            _productRepository = productRepository;
            _colorRepository = colorRepository;
            _auditLogRepository = auditLogRepository;
            _productVariantRepository = productVariantRepository;
        }

        public async Task<Result<ProductImageDto>> Handle(CreateProductImageCommand request, CancellationToken ct)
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

            if(request.ColorId.HasValue)
            {
                var color = await _colorRepository.GetByIdAsync(request.ColorId.Value, ct);
                if (color == null)
                {
                    return Result<ProductImageDto>.Failure("Color not found.", ErrorCodes.NotFound);
                }
            }

            // Max images count = max(variants color count * 2 || 10) 
            var maxImageCount = await _productImageRepository.GetMaxAllowedImagesAsync(product.Id, ct);
            var (totalImageCount, colorAssignedImageCount) = await _productImageRepository.GetCountAsync(product.Id, request.ColorId, ct);

            if (totalImageCount >= maxImageCount)
            {
                return Result<ProductImageDto>.Failure("Maximum allowed product images count has reached.", ErrorCodes.Conflict);
            }

            // setup primary for the first image
            var isPrimary = false;
            var primaryImage = await _productImageRepository.GetPrimaryImageAsync(product.Id, ct);
            if(primaryImage == null)
            {
                isPrimary = true;
            }

            var image = await _productImageRepository.CreateAsync(new Domain.Entities.ProductImage
            {
                Id = Guid.NewGuid(),
                ProductId = product.Id,
                ColorId = request.ColorId,
                AltText = request.AltText,
                ImageUrl = request.ImageUrl,
                IsPrimary = isPrimary,
                CreatedAt = DateTimeOffset.UtcNow
            });

            if(image == null)
            {
                return Result<ProductImageDto>.Failure("Create product image failed.", ErrorCodes.OperationFailed);
            }

            // Audit Logs
            var auditLogValues = JsonSerializer.Serialize(new
            {
                ProductId = image.ProductId,
                Color = image.ColorId,
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                Id = Guid.NewGuid(),
                ClerkUserId = clerkUserId,
                Action = AuditLogActions.ProductImageCreated,
                EntityId = image.Id,
                Values = auditLogValues,
                Description = $"Product image {image.Id} created for the product {image.ProductId}.",
                IpAddress = _userContext.GetClientIp(),
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<ProductImageDto>.Success(new ProductImageDto
            {
                Id = image.Id,
                ProductId = image.ProductId,
                ImageUrl = image.ImageUrl,
                AltText = image.AltText,
                IsPrimary = image.IsPrimary,
                CreatedAt = image.CreatedAt,
                UpdatedAt = image.UpdatedAt,
                Color = image.Color == null ? null : new ColorDto
                {
                    Id = image.Color.Id,
                    Name = image.Color.Name,
                    HexCode = image.Color.HexCode,
                    SwatchImageUrl = image.Color.SwatchImageUrl,
                    IsActive = image.Color.IsActive,
                    CreatedAt = image.Color.CreatedAt,
                    UpdatedAt = image.Color.UpdatedAt
                }
            });
        }
    }
}