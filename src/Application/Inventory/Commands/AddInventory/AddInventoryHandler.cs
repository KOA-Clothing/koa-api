using Domain.Behaviors;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Application.Inventory.Commands.AddInventory
{
    public class AddInventoryHandler : IRequestHandler<AddInventoryCommand, Result<AddInventoryResponse>>
    {
        private readonly IUserContext _userContext;
        private readonly IInventoryRepository _inventoryRepository;
        private readonly IAuditLogRepository _auditLogRepository;

        public AddInventoryHandler(
            IUserContext userContext,
            IInventoryRepository inventoryRepository,
            IAuditLogRepository auditLogRepository
            )
        {
            _userContext = userContext;
            _inventoryRepository = inventoryRepository;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<Result<AddInventoryResponse>> Handle(AddInventoryCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<AddInventoryResponse>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var current = await _inventoryRepository.GetByIdAsync(request.InventoryId, ct);
            if(current == null)
            {
                return Result<AddInventoryResponse>.Failure("Inventory not found.", ErrorCodes.NotFound);
            }

            // This endpoint is additive: the validator guarantees a positive
            // quantity, so there is no "would go negative" case to guard here.
            // (The previous `current.Quantity < request.Quantity` check rejected
            // legitimate adds — e.g. 0 + 5 — as if they were decrements.)
            current.Quantity += request.Quantity;
            current.UpdatedAt = DateTimeOffset.UtcNow;

            var updated = await _inventoryRepository.UpdateAsync(current, ct);
            if(updated == null)
            {
                return Result<AddInventoryResponse>.Failure("Failed to update inventory.", ErrorCodes.OperationFailed);
            }

            // Add Stock Movement Record
            var stockMovement = await _inventoryRepository.AddStockMovementRecordAsync(new StockMovement
            {
                Id = Guid.NewGuid(),
                InventoryId = updated.Id,
                MovementType = StockMovementType.IN,
                QuantityChanged = request.Quantity,
                CreatedByClerkId = clerkUserId,
                CreatedAt = DateTimeOffset.UtcNow
            }, ct);

            if (stockMovement == null)
            {
                return Result<AddInventoryResponse>.Failure("Failed to record stock movement.", ErrorCodes.OperationFailed);
            }

            // Audit Logs
            var auditLogValues = JsonSerializer.Serialize(new
            {
                InventoryId = updated.Id,
                VariantId = updated.VariantId,
                NewQuantity = updated.Quantity,
                StockMovementId = stockMovement.Id,
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                Id = Guid.NewGuid(),
                ClerkUserId = clerkUserId,
                Action = AuditLogActions.InventoryIncreased,
                EntityId = updated.Id,
                Values = auditLogValues,
                Description = $"Inventory {updated.Id} increased.",
                IpAddress = _userContext.GetClientIp(),
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<AddInventoryResponse>.Success(new AddInventoryResponse
            {
                InventoryId = updated.Id,
                VariantId = updated.VariantId,
                Quantity = updated.Quantity,
                UpdatedAt = updated.UpdatedAt
            });
        }
    }
}
