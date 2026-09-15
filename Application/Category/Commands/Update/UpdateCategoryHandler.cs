using Application.Category.Commands.ToggleActiveStatus;
using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using Infrastructure.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Application.Category.Commands.Update
{
    public class UpdateCategoryHandler : IRequestHandler<UpdateCategoryCommand, Result<CategoryDto>>
    {
        private readonly IUserContext _userContext;
        private readonly ICategoryRepository _categoryRepository;
        private readonly ISupabaseStorageService _supabaseStorageService;
        private readonly IAuditLogRepository _auditLogRepository;

        public UpdateCategoryHandler(
            IUserContext userContext,
            ICategoryRepository categoryRepository,
            ISupabaseStorageService supabaseStorageService,
            IAuditLogRepository auditLogRepository
            )
        {
            _userContext = userContext;
            _categoryRepository = categoryRepository;
            _supabaseStorageService = supabaseStorageService;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<Result<CategoryDto>> Handle(UpdateCategoryCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<CategoryDto>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var current = await _categoryRepository.GetByIdAsync(request.CategoryId, ct);
            if (current == null)
            {
                return Result<CategoryDto>.Failure("Category not found.", ErrorCodes.ResourceNotFound);
            }

            if(current.SizeGuideUrl != request.SizeGuideUrl && !string.IsNullOrEmpty(current.SizeGuideUrl))
            {
                await _supabaseStorageService.DeleteImageAsync(current.SizeGuideUrl, ct);
            }

            current.Name = request.Name;
            current.Description = request.Description;
            current.SizeGuideUrl = request.SizeGuideUrl;
            current.SortOrder = request.SortOrder;
            current.UpdatedAt = DateTimeOffset.UtcNow;

            var updated = await _categoryRepository.UpdateAsync(current, ct);
            if(updated == null)
            {
                return Result<CategoryDto>.Failure("Failed to update category.", ErrorCodes.OperationFailed);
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
                Action = AuditLogActions.CategoryDeleted,
                EntityId = updated.Id,
                Values = auditLogValues,
                Description = $"Category {updated.Id} updated.",
                IpAddress = _userContext.GetClientIp(),
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<CategoryDto>.Success(new CategoryDto
            {
                Id = updated.Id,
                Name = updated.Name,
                Description = updated.Description,
                IsActive = updated.IsActive,
                SizeGuideUrl = updated.SizeGuideUrl,
                SortOrder = updated.SortOrder,
                CreatedAt = updated.CreatedAt,
                UpdatedAt = updated.UpdatedAt
            });
        }
    }
}
