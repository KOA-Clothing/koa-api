using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using Infrastructure.Repositories;
using Infrastructure.Services;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Application.ProductImage.Commands.Delete
{
    public class DeleteProductImageHandler : IRequestHandler<DeleteProductImageCommand, Result<DeleteProductImageResponse>>
    {
        private readonly IUserContext _userContext;
        private readonly IProductImageRepository _productImageRepository;
        private readonly IProductRepository _productRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly ISupabaseStorageService _supabaseStorageService;
        public DeleteProductImageHandler(
            IUserContext userContext,
            IProductImageRepository productImageRepository,
            IProductRepository productRepository,
            IAuditLogRepository auditLogRepository,
            ISupabaseStorageService supabaseStorageService
            )
        {
            _userContext = userContext;
            _productImageRepository = productImageRepository;
            _productRepository = productRepository;
            _auditLogRepository = auditLogRepository;
            _supabaseStorageService = supabaseStorageService;   
        }

        public async Task<Result<DeleteProductImageResponse>> Handle(DeleteProductImageCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<DeleteProductImageResponse>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var product = await _productRepository.GetByIdAsync(request.ProductId, ct);
            if (product == null)
            {
                return Result<DeleteProductImageResponse>.Failure("Product not found.", ErrorCodes.NotFound);
            }

            var productImage = await _productImageRepository.GetByIdAsync(product.Id, request.ProductImageId, ct);
            if (productImage == null)
            {
                return Result<DeleteProductImageResponse>.Failure("Product image not found.", ErrorCodes.NotFound);
            }

            var (totalCount, colorAssignedCount) = await _productImageRepository.GetCountAsync(product.Id, null, ct);

            if (totalCount <= 1)
            {
                return Result<DeleteProductImageResponse>.Failure("Cannot delete the last product image.", ErrorCodes.InvalidOperation);
            }

            var deleted = await _productImageRepository.DeleteAsync(productImage, ct);
            if(deleted == null)
            {
                return Result<DeleteProductImageResponse>.Failure("Failed to delete product image.", ErrorCodes.OperationFailed);
            }

            if (!string.IsNullOrEmpty(deleted.ImageUrl))
            {
                await _supabaseStorageService.DeleteImageAsync(deleted.ImageUrl, ct);
            }

            // Add a log
            var auditLogValues = JsonSerializer.Serialize(new
            {
                ProductId = deleted.ProductId,
                ProductImageId = deleted.Id,
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                ClerkUserId = clerkUserId,
                Action = AuditLogActions.ProductImageDeleted,
                EntityId = deleted.Id,
                Values = auditLogValues,
                Description = $"Product image {deleted.Id} deleted.",
                IpAddress = _userContext.GetClientIp(),
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<DeleteProductImageResponse>.Success(new DeleteProductImageResponse
            {
                ProductId = product.Id,
                ProductImageId = productImage.Id,
                DeletedAt = deleted.DeletedAt ?? DateTimeOffset.UtcNow
            });
        }
    }
}
