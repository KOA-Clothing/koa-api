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

namespace Application.ProductVariant.Commands.ToggleActiveStatus
{
    public class ToggleProductVariantActiveStatusHandler : IRequestHandler<ToggleProductVariantActiveStatusCommand, Result<ToggleProductVariantActiveStatusResponse>>
    {
        private readonly IUserContext _userContext;
        private readonly IProductVariantRepository _productVariantRepository;
        private readonly IAuditLogRepository _auditLogRepository;

        public ToggleProductVariantActiveStatusHandler(
            IUserContext userContext,
            IProductVariantRepository productVariantRepository,
            IAuditLogRepository auditLogRepository
            )
        {
            _userContext = userContext;
            _productVariantRepository = productVariantRepository;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<Result<ToggleProductVariantActiveStatusResponse>> Handle(ToggleProductVariantActiveStatusCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<ToggleProductVariantActiveStatusResponse>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var current = await _productVariantRepository.GetByIdAsync(request.VariantId, ct);
            if (current == null)
            {
                return Result<ToggleProductVariantActiveStatusResponse>.Failure("Product variant not found.", ErrorCodes.ResourceNotFound);
            }

            current.IsActive = !current.IsActive;
            current.UpdatedAt = DateTimeOffset.UtcNow;

            var updated = await _productVariantRepository.UpdateAsync(current, ct);
            if (updated == null)
            {
                return Result<ToggleProductVariantActiveStatusResponse>.Failure("Failed to update product variant.", ErrorCodes.OperationFailed);
            }

            // Audit Logs
            var auditLogValues = JsonSerializer.Serialize(new
            {
                ProductName = updated.Product.Name,
                Size = updated.Size,
                Color = updated.Color.Name
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                Id = Guid.NewGuid(),
                ClerkUserId = clerkUserId,
                Action = AuditLogActions.ProductActiveStatusToggled,
                EntityId = updated.Id,
                Values = auditLogValues,
                Description = $"Product variant {updated.Id} active status toggled.",
                IpAddress = _userContext.GetClientIp(),
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<ToggleProductVariantActiveStatusResponse>.Success(new ToggleProductVariantActiveStatusResponse
            {
                Id = updated.Id,
                IsActive = updated.IsActive,
                UpdatedAt = updated.UpdatedAt
            });
        }
    }
}
