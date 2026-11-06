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
    public class DeleteCategoryHandler : IRequestHandler<DeleteCategoryCommand, Result<DeleteCategoryResponse>>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUserContext _userContext;
        private readonly IStorageService _supabaseStorageService;
        private readonly IAuditLogRepository _auditLogRepository;

        public DeleteCategoryHandler(
            ICategoryRepository categoryRepository,
            IUserContext userContext,  
            IStorageService supabaseStorageService,
            IAuditLogRepository auditLogRepository
            )
        {
            _categoryRepository = categoryRepository;
            _userContext = userContext;
            _supabaseStorageService = supabaseStorageService;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<Result<DeleteCategoryResponse>> Handle(DeleteCategoryCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<DeleteCategoryResponse>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            // After implementing Products table,
            // we should check if there are any products associated with this category before allowing deletion.

            var current = await _categoryRepository.GetByIdAsync(request.CategoryId, ct);
            if (current == null)
            {
                return Result<DeleteCategoryResponse>.Failure("Category not found.", ErrorCodes.ResourceNotFound);
            }

            var isAssociatedWithProducts = await _categoryRepository.IsAssociatedWithNonDeletedProducts(current, ct);
            if (isAssociatedWithProducts)
            {
                return Result<DeleteCategoryResponse>.Failure("Cannot delete a category associated with products.", ErrorCodes.OperationFailed);
            }

            var deleted = await _categoryRepository.DeleteAsync(current, ct);
            if (deleted == null)
            {
                return Result<DeleteCategoryResponse>.Failure("Failed to delete category.", ErrorCodes.OperationFailed);
            }

            if(!string.IsNullOrEmpty(deleted.SizeGuideUrl))
            {
                await _supabaseStorageService.DeleteImageAsync(deleted.SizeGuideUrl, ct);
            }

            // Add a log
            var auditLogValues = JsonSerializer.Serialize(new
            {
                Name = deleted.Name,
                Description = deleted.Description,
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                ClerkUserId = clerkUserId,
                Action = AuditLogActions.CategoryDeleted,
                EntityId = deleted.Id,
                Values = auditLogValues,
                Description = $"Category {deleted.Id} deleted.",
                IpAddress = _userContext.GetClientIp(),
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<DeleteCategoryResponse>.Success(new DeleteCategoryResponse
            {
                Id = deleted.Id,
                Name = deleted.Name,
                DeletedAt = deleted.DeletedAt
            });
        }
    }
}
