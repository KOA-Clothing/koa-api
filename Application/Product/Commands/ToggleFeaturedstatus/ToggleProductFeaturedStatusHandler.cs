using Application.Product.Commands.ToggleActiveStatus;
using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Infrastructure.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Application.Product.Commands.ToggleFeaturedstatus
{
    public class ToggleProductFeaturedStatusHandler : IRequestHandler<ToggleProductFeaturedStatusCommand, Result<ToggleProductFeaturedStatusResponse>>
    {
        private readonly IProductRepository _productRepository;
        private readonly IUserContext _userContext;
        private readonly IAuditLogRepository _auditLogRepository;

        public ToggleProductFeaturedStatusHandler(
            IProductRepository productRepository,
            IUserContext userContext,
            IAuditLogRepository auditLogRepository
            )
        {
            _productRepository = productRepository;
            _userContext = userContext;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<Result<ToggleProductFeaturedStatusResponse>> Handle(ToggleProductFeaturedStatusCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<ToggleProductFeaturedStatusResponse>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var current = await _productRepository.GetByIdAsync(request.ProductId, ct);
            if (current == null)
            {
                return Result<ToggleProductFeaturedStatusResponse>.Failure("Product not found.", ErrorCodes.ResourceNotFound);
            }

            current.IsFeatured = !current.IsFeatured;
            current.UpdatedAt = DateTimeOffset.UtcNow;

            var updated = await _productRepository.UpdateAsync(current, ct);
            if (updated == null)
            {
                return Result<ToggleProductFeaturedStatusResponse>.Failure("Failed to update product.", ErrorCodes.OperationFailed);
            }

            // Audit Logs
            var auditLogValues = JsonSerializer.Serialize(new
            {
                Name = updated.Name,
                Description = updated.Description,
                CostPrice = updated.CostPrice,
                SellingPrice = updated.SellingPrice,
                CategoryId = updated.CategoryId
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                Id = Guid.NewGuid(),
                ClerkUserId = clerkUserId,
                Action = AuditLogActions.ProductFeaturedStatusToggled,
                EntityId = updated.Id,
                Values = auditLogValues,
                Description = $"Product {updated.Id} featured status toggled.",
                IpAddress = _userContext.GetClientIp(),
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<ToggleProductFeaturedStatusResponse>.Success(new ToggleProductFeaturedStatusResponse
            {
                Id = updated.Id,
                IsFeatured = updated.IsFeatured,
                UpdatedAt = updated.UpdatedAt
            });
        }
    }
}
