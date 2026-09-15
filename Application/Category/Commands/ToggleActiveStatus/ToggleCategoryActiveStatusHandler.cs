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

namespace Application.Category.Commands.ToggleActiveStatus
{
    public class ToggleCategoryActiveStatusHandler : IRequestHandler<ToggleCategoryActiveStatusCommand, Result<ToggleCategoryActiveStatusResponse>>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUserContext _userContext;
        private readonly IAuditLogRepository _auditLogRepository;

        public ToggleCategoryActiveStatusHandler(
            ICategoryRepository categoryRepository,
            IUserContext userContext,
            IAuditLogRepository auditLogRepository
            )
        {
            _categoryRepository = categoryRepository;
            _userContext = userContext;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<Result<ToggleCategoryActiveStatusResponse>> Handle(ToggleCategoryActiveStatusCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<ToggleCategoryActiveStatusResponse>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var current = await _categoryRepository.GetByIdAsync(request.CategoryId, ct);
            if (current == null)
            {
                return Result<ToggleCategoryActiveStatusResponse>.Failure("Category not found.", ErrorCodes.ResourceNotFound);
            }

            current.IsActive = !current.IsActive;
            current.UpdatedAt = DateTimeOffset.UtcNow;

            var updated = await _categoryRepository.UpdateAsync(current, ct);
            if (updated == null)
            {
                return Result<ToggleCategoryActiveStatusResponse>.Failure("Failed to update category.", ErrorCodes.OperationFailed);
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
                Action = AuditLogActions.CategoryActiveStatusToggled,
                EntityId = updated.Id,
                Values = auditLogValues,
                Description = $"Category {updated.Id} active status toggled.",
                IpAddress = _userContext.GetClientIp(),
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<ToggleCategoryActiveStatusResponse>.Success(new ToggleCategoryActiveStatusResponse
            {
                Id = updated.Id,
                IsActive = updated.IsActive,
                UpdatedAt = updated.UpdatedAt
            });
        }
    }
}
