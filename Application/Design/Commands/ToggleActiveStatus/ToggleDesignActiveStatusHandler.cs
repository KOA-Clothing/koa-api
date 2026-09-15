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

namespace Application.Design.Commands.ToggleActiveStatus
{
    public class ToggleDesignActiveStatusHandler : IRequestHandler<ToggleDesignActiveStatusCommand, Result<ToggleDesignActiveStatusResponse>>
    {
        private readonly IDesignRepository _designRepository;
        private readonly IUserContext _userContext;
        private readonly IAuditLogRepository _auditLogRepository;

        public ToggleDesignActiveStatusHandler(
            IUserContext userContext,
            IDesignRepository designRepository,
            IAuditLogRepository auditLogRepository
            )
        {
            _userContext = userContext;
            _designRepository = designRepository;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<Result<ToggleDesignActiveStatusResponse>> Handle(ToggleDesignActiveStatusCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<ToggleDesignActiveStatusResponse>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var current = await _designRepository.GetByIdAsync(request.DesignId, ct);
            if (current == null)
            {
                return Result<ToggleDesignActiveStatusResponse>.Failure("Category not found.", ErrorCodes.ResourceNotFound);
            }

            current.IsActive = !current.IsActive;
            current.UpdatedAt = DateTimeOffset.UtcNow;

            var updated = await _designRepository.UpdateAsync(current, ct);
            if (updated == null)
            {
                return Result<ToggleDesignActiveStatusResponse>.Failure("Failed to update category.", ErrorCodes.OperationFailed);
            }

            // Add a log
            var auditLogValues = JsonSerializer.Serialize(new
            {
                Name = updated.Name,
                Description = updated.Description,
                ActiveStatus = updated.IsActive ? "active" : "inactive"
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                ClerkUserId = clerkUserId,
                Action = AuditLogActions.DesignActiveStatusToggled,
                EntityId = updated.Id,
                Values = auditLogValues,
                Description = $"Design {updated.Id} updated.",
                IpAddress = _userContext.GetClientIp(),
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<ToggleDesignActiveStatusResponse>.Success(new ToggleDesignActiveStatusResponse
            {
                Id = updated.Id,
                IsActive = updated.IsActive,
                UpdatedAt = updated.UpdatedAt
            });
        }
    }
}
