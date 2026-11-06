using Application.Category.Commands.Update;
using Application.Product.Commands.ChangeProductGender;
using Application.ProductVariant.Commands.Delete;
using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Infrastructure.Repositories;
using Infrastructure.Services;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Application.Product.Commands.Delete
{
    public class DeleteProductHandler : IRequestHandler<DeleteProductCommand, Result<DeleteProductResponse>>
    {
        private readonly IUserContext _userContext;
        private readonly IProductRepository _productRepository;
        private readonly IStorageService _supabaseStorageService;
        private readonly IAuditLogRepository _auditLogRepository;

        public DeleteProductHandler(
            IUserContext userContext,
            IProductRepository productRepository,
            IStorageService supabaseStorageService,
            IAuditLogRepository auditLogRepository
            )
        {
            _userContext = userContext;
            _productRepository = productRepository;
            _supabaseStorageService = supabaseStorageService;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<Result<DeleteProductResponse>> Handle(DeleteProductCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<DeleteProductResponse>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            // After implementing Products table,
            // we should check if there are any products associated with this category before allowing deletion.

            var current = await _productRepository.GetByIdAsync(request.ProductId, ct);
            if (current == null)
            {
                return Result<DeleteProductResponse>.Failure("Product not found.", ErrorCodes.ResourceNotFound);
            }

            var deleted = await _productRepository.DeleteAsync(current, ct);
            if (deleted == null)
            {
                return Result<DeleteProductResponse>.Failure("Failed to delete product.", ErrorCodes.OperationFailed);
            }

            if (!string.IsNullOrEmpty(deleted.SizeGuide))
            {
                await _supabaseStorageService.DeleteImageAsync(deleted.SizeGuide, ct);
            }

            // Audit Logs
            var auditLogValues = JsonSerializer.Serialize(new
            {
                Name = deleted.Name,
                Description = deleted.Description,
                CostPrice = deleted.CostPrice,
                SellingPrice = deleted.SellingPrice,
                CategoryId = deleted.CategoryId
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                Id = Guid.NewGuid(),
                ClerkUserId = clerkUserId,
                Action = AuditLogActions.ProductDeleted,
                EntityId = deleted.Id,
                Values = auditLogValues,
                Description = $"Product {deleted.Id} deleted.",
                IpAddress = _userContext.GetClientIp(),
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<DeleteProductResponse>.Success(new DeleteProductResponse
            {
                ProductId = deleted.Id,
                DeletedAt = deleted.DeletedAt
            });
        }
    }
}
