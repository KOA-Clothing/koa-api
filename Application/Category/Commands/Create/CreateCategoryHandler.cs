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

namespace Application.Category.Commands.Create
{
    public class CreateCategoryHandler : IRequestHandler<CreateCategoryCommand, Result<CategoryDto>>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUserContext _userContext;
        private readonly IAuditLogRepository _auditLogRepository;
        public CreateCategoryHandler(
            ICategoryRepository categoryRepository,
            IUserContext userContext,
            IAuditLogRepository auditLogRepository
            )
        {
            _categoryRepository = categoryRepository;
            _userContext = userContext;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<Result<CategoryDto>> Handle(CreateCategoryCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<CategoryDto>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var category = await _categoryRepository.CreateAsync(new Domain.Entities.Category
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                SizeGuideUrl = request.SizeGuideUrl,
                Description = request.Description,
                SortOrder = request.SortOrder,
                IsActive = false,
                CreatedAt = DateTimeOffset.UtcNow
            }, ct);

            if (category == null)
            {
                return Result<CategoryDto>.Failure("Failed to create category", ErrorCodes.OperationFailed);
            }

            // Add a log
            var auditLogValues = JsonSerializer.Serialize(new
            {
                Name = category.Name,
                Description = category.Description,
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                ClerkUserId = clerkUserId,
                Action = AuditLogActions.CategoryCreated,
                EntityId = category.Id,
                Values = auditLogValues,
                Description = $"New category {category.Id} created.",
                IpAddress = _userContext.GetClientIp(),
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<CategoryDto>.Success(new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                SizeGuideUrl = category.SizeGuideUrl,
                SortOrder = category.SortOrder,
                IsActive = category.IsActive,
                CreatedAt = category.CreatedAt,
                UpdatedAt = category.UpdatedAt,
            });
        }
    }
}
