using Application.Inventory.Commands.AddInventory;
using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Application.Inventory.Commands.SetLowStockThreshold
{
    public class SetLowStockThresholdHandler : IRequestHandler<SetLowStockThresholdCommand, Result<SetLowStockThresholdResponse>>
    {
        private readonly IUserContext _userContext;
        private readonly IInventoryRepository _inventoryRepository;
        private readonly IAuditLogRepository _auditLogRepository;

        public SetLowStockThresholdHandler(
            IUserContext userContext,
            IInventoryRepository inventoryRepository,
            IAuditLogRepository auditLogRepository
            )
        {
            _userContext = userContext;
            _inventoryRepository = inventoryRepository;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<Result<SetLowStockThresholdResponse>> Handle(SetLowStockThresholdCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<SetLowStockThresholdResponse>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var current = await _inventoryRepository.GetByIdAsync(request.InventoryId, ct);
            if (current == null)
            {
                return Result<SetLowStockThresholdResponse>.Failure("Inventory not found.", ErrorCodes.NotFound);
            }

            current.LowStockThreshold = request.LowStockThreshold;
            current.UpdatedAt = DateTimeOffset.UtcNow;

            var updated = await _inventoryRepository.UpdateAsync(current, ct);
            if (updated == null)
            {
                return Result<SetLowStockThresholdResponse>.Failure("Failed to update inventory.", ErrorCodes.OperationFailed);
            }

            // Audit Logs
            var auditLogValues = JsonSerializer.Serialize(new
            {
                InventoryId = updated.Id,
                VariantId = updated.VariantId,
                LowStockThreshold = updated.LowStockThreshold,
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                Id = Guid.NewGuid(),
                ClerkUserId = clerkUserId,
                Action = AuditLogActions.LowStockThresholdUpdated,
                EntityId = updated.Id,
                Values = auditLogValues,
                Description = $"LowStockThreshold of {updated.Id} updated.",
                IpAddress = _userContext.GetClientIp(),
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<SetLowStockThresholdResponse>.Success(new SetLowStockThresholdResponse
            {
                InventoryId = updated.Id,
                VariantId = updated.VariantId,
                LowStockThreshold = updated.LowStockThreshold ?? 0,
                UpdatedAt = updated.UpdatedAt
            });
        }
    }
}
