using Application.ProductVariant.Commands.Delete;
using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;
using System.Text.Json;

namespace Application.ProductVariant.Commands.Create
{
    public class CreateVariantHandler : IRequestHandler<CreateVariantCommand, Result<ProductVariantDto>>
    {
        private readonly IUserContext _userContext;
        private readonly IProductVariantRepository _productVariantRepository;
        private readonly IAuditLogRepository _auditLogRepository;

        public CreateVariantHandler(
            IUserContext userContext,
            IProductVariantRepository productVariantRepository,
            IAuditLogRepository auditLogRepository
            )
        {
            _userContext = userContext;
            _productVariantRepository = productVariantRepository;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<Result<ProductVariantDto>> Handle(CreateVariantCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<ProductVariantDto>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var exitingVariant = await _productVariantRepository.GetByParamsAsync(request.ProductId, request.ColorId, request.Size, ct);

            if(exitingVariant != null)
            {
                return Result<ProductVariantDto>.Failure("Variant already exists.", ErrorCodes.Conflict);
            }

            var existingSku = await _productVariantRepository.GetBySkuAsync(request.Sku, ct);
            if (existingSku != null)
            {
                return Result<ProductVariantDto>.Failure("Sku already exists.", ErrorCodes.Conflict);
            }

            var variant = await _productVariantRepository.CreateAsync(new Domain.Entities.ProductVariant
            {
                Id = Guid.NewGuid(),
                ProductId = request.ProductId,
                ColorId = request.ColorId,
                Size = request.Size,
                Sku = request.Sku,
                IsActive = false,
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            if (variant == null)
            {
                return Result<ProductVariantDto>.Failure("Failed to create variant.", ErrorCodes.OperationFailed);
            }

            // Audit Logs
            var auditLogValues = JsonSerializer.Serialize(new
            {
                ProductName = variant.Product.Name,
                Size = variant.Size,
                Color = variant.Color.Name
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                Id = Guid.NewGuid(),
                ClerkUserId = clerkUserId,
                Action = AuditLogActions.ProductVariantCreated,
                EntityId = variant.Id,
                Values = auditLogValues,
                Description = $"Product variant {variant.Id} created.",
                IpAddress = _userContext.GetClientIp(),
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<ProductVariantDto>.Success(new ProductVariantDto
            {
                Id = variant.Id,
                ProductId = variant.ProductId,
                Color = new ColorDto
                {
                    Id = variant.Color.Id,
                    Name = variant.Color.Name,
                    HexCode = variant.Color.HexCode,
                    SwatchImageUrl = variant.Color.SwatchImageUrl,
                    IsActive = variant.Color.IsActive,
                    CreatedAt = variant.Color.CreatedAt,
                    UpdatedAt = variant.Color.UpdatedAt
                },
                IsActive = variant.IsActive,
                CreatedAt = variant.CreatedAt,
                Size = variant.Size,
                Sku = variant.Sku,
                UpdatedAt = variant.UpdatedAt,
            });
        }
    }
}
