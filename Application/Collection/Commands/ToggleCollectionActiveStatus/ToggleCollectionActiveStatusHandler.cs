using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Application.Collection.Commands.ToggleCollectionActiveStatus
{

    public class ToggleCollectionActiveStatusHandler : IRequestHandler<ToggleCollectionActiveStatusCommand, Result<ToggleCollectionActiveStatusResponse>>
    {
        private readonly IUserContext _userContext;
        private readonly ICollectionRepository _collectionRepository;
        private readonly IAuditLogRepository _auditLogRepository;

        public ToggleCollectionActiveStatusHandler(
            IUserContext userContext,
            ICollectionRepository collectionRepository,
            IAuditLogRepository auditLogRepository
            )
        {
            _userContext = userContext;
            _collectionRepository = collectionRepository;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<Result<ToggleCollectionActiveStatusResponse>> Handle(ToggleCollectionActiveStatusCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<ToggleCollectionActiveStatusResponse>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var current = await _collectionRepository.GetByIdAsync(request.CollectionId, ct);

            if (current == null)
            {
                return Result<ToggleCollectionActiveStatusResponse>.Failure("Collection not found.", ErrorCodes.NotFound);
            }

            current.IsActive = !current.IsActive;
            current.UpdatedAt = DateTimeOffset.UtcNow;

            var updated = await _collectionRepository.UpdateAsync(current, ct);
            if(updated == null)
            {
                return Result<ToggleCollectionActiveStatusResponse>.Failure("Failed to update collection.", ErrorCodes.OperationFailed);
            }

            // Add a log
            var auditLogValues = JsonSerializer.Serialize(new
            {
                Name = updated.Name,
                Description = updated.Description,
                IsActive = updated.IsActive,
                UpdatedAt = updated.UpdatedAt
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                ClerkUserId = clerkUserId,
                Action = AuditLogActions.CollectionUpdated,
                EntityId = updated.Id,
                Values = auditLogValues,
                Description = $"Collection {updated.Id} updated.",
                IpAddress = _userContext.GetClientIp(),
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<ToggleCollectionActiveStatusResponse>.Success(new ToggleCollectionActiveStatusResponse
            {
                Id = updated.Id,
                Name = updated.Name,
                IsActive = updated.IsActive,
                UpdatedAt = updated.UpdatedAt
            });
        }
    }
}
