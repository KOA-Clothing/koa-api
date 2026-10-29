using Application.Design.Commands.ToggleActiveStatus;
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

namespace Application.Color.Commands.ToggleActiveStatus
{
    public class ToggleColorActiveStatusHandler : IRequestHandler<ToggleColorActiveStatusCommand, Result<ToggleColorActiveStatusResponse>>
    {
        private readonly IColorRepository _colorRepository;
        private readonly IUserContext _userContext;
        private readonly IAuditLogRepository _auditLogRepository;

        public ToggleColorActiveStatusHandler(
            IColorRepository colorRepository,
            IUserContext userContext,
            IAuditLogRepository auditLogRepository
            )
        {
            _colorRepository = colorRepository;
            _userContext = userContext;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<Result<ToggleColorActiveStatusResponse>> Handle(ToggleColorActiveStatusCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<ToggleColorActiveStatusResponse>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var current = await _colorRepository.GetByIdAsync(request.ColorId, ct);
            if (current == null)
            {
                return Result<ToggleColorActiveStatusResponse>.Failure("Color not found.", ErrorCodes.ResourceNotFound);
            }

            current.IsActive = !current.IsActive;
            current.UpdatedAt = DateTimeOffset.UtcNow;

            var updated = await _colorRepository.UpdateAsync(current, ct);
            if (updated == null)
            {
                return Result<ToggleColorActiveStatusResponse>.Failure("Failed to update color.", ErrorCodes.OperationFailed);
            }

            // Add a log
            var auditLogValues = JsonSerializer.Serialize(new
            {
                Name = updated.Name,
                HexCode = updated.HexCode,
                ActiveStatus = updated.IsActive ? "active" : "inactive",
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                ClerkUserId = clerkUserId,
                Action = AuditLogActions.ColorActiveStatusToggled,
                EntityId = updated.Id,
                Values = auditLogValues,
                Description = $"Color {updated.Id} updated.",
                IpAddress = _userContext.GetClientIp(),
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<ToggleColorActiveStatusResponse>.Success(new ToggleColorActiveStatusResponse
            {
                Id = updated.Id,
                IsActive = updated.IsActive,
                UpdatedAt = updated.UpdatedAt
            });
        }
    }
}
