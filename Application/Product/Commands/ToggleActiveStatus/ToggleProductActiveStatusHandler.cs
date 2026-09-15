using Application.Category.Commands.ToggleActiveStatus;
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

namespace Application.Product.Commands.ToggleActiveStatus
{
    public class ToggleProductActiveStatusHandler : IRequestHandler<ToggleProductActiveStatusCommand, Result<ToggleProductActiveStatusResponse>>
    {
        private readonly IProductRepository _productRepository;
        private readonly IUserContext _userContext;
        private readonly IAuditLogRepository _auditLogRepository;

        public ToggleProductActiveStatusHandler(
            IProductRepository productRepository,
            IUserContext userContext,
            IAuditLogRepository auditLogRepository
            )
        {
            _productRepository = productRepository;
            _userContext = userContext;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<Result<ToggleProductActiveStatusResponse>> Handle(ToggleProductActiveStatusCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<ToggleProductActiveStatusResponse>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var current = await _productRepository.GetByIdAsync(request.ProductId, ct);
            if (current == null)
            {
                return Result<ToggleProductActiveStatusResponse>.Failure("Product not found.", ErrorCodes.ResourceNotFound);
            }

            current.IsActive = !current.IsActive;
            current.UpdatedAt = DateTimeOffset.UtcNow;

            var updated = await _productRepository.UpdateAsync(current, ct);
            if (updated == null)
            {
                return Result<ToggleProductActiveStatusResponse>.Failure("Failed to update product.", ErrorCodes.OperationFailed);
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
                Action = AuditLogActions.ProductActiveStatusToggled,
                EntityId = updated.Id,
                Values = auditLogValues,
                Description = $"Product {updated.Id} active status toggled.",
                IpAddress = _userContext.GetClientIp(),
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<ToggleProductActiveStatusResponse>.Success(new ToggleProductActiveStatusResponse
            {
                Id = updated.Id,
                IsActive = updated.IsActive,
                UpdatedAt = updated.UpdatedAt
            });
        }
    }
}
