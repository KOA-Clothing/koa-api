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

namespace Application.Design.Commands.Update
{
    public class UpdateDesignHandler : IRequestHandler<UpdateDesignCommand, Result<DesignDto>>
    {
        private readonly IUserContext _userContext;
        private readonly IDesignRepository _designRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        public UpdateDesignHandler(
            IUserContext userContext,
            IDesignRepository designRepository,
            IAuditLogRepository auditLogRepository
            )
        {
            _userContext = userContext;
            _designRepository = designRepository;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<Result<DesignDto>> Handle(UpdateDesignCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<DesignDto>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var current = await _designRepository.GetByIdAsync(request.DesignId, ct);
            if (current == null)
            {
                return Result<DesignDto>.Failure("Design not found.", ErrorCodes.ResourceNotFound);
            }

            current.Name = request.Name;
            current.Description = request.Description;
            current.UpdatedAt = DateTimeOffset.UtcNow;

            var updated = await _designRepository.UpdateAsync(current, ct);
            if (updated == null)
            {
                return Result<DesignDto>.Failure("Failed to update design.", ErrorCodes.OperationFailed);
            }

            // Add a log
            var auditLogValues = JsonSerializer.Serialize(new
            {
                Name = updated.Name,
                Description = updated.Description,
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                ClerkUserId = clerkUserId,
                Action = AuditLogActions.DesignUpdated,
                EntityId = updated.Id,
                Values = auditLogValues,
                Description = $"Design {updated.Id} updated.",
                IpAddress = _userContext.GetClientIp(),
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<DesignDto>.Success(new DesignDto
            {
                Id = updated.Id,
                Name = updated.Name,
                Description = updated.Description,
                IsActive = updated.IsActive,
                CreatedAt = updated.CreatedAt,
                UpdatedAt = updated.UpdatedAt
            });
        }
    }
}
