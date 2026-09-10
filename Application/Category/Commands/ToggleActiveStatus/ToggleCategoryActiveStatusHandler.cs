using Domain.Behaviors;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Category.Commands.ToggleActiveStatus
{
    public class ToggleCategoryActiveStatusHandler : IRequestHandler<ToggleCategoryActiveStatusCommand, Result<CategoryDto>>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUserContext _userContext;

        public ToggleCategoryActiveStatusHandler(
            ICategoryRepository categoryRepository,
            IUserContext userContext
            )
        {
            _categoryRepository = categoryRepository;
            _userContext = userContext;
        }

        public async Task<Result<CategoryDto>> Handle(ToggleCategoryActiveStatusCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<CategoryDto>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var current = await _categoryRepository.GetByIdAsync(request.CategoryId, ct);
            if (current == null)
            {
                return Result<CategoryDto>.Failure($"Category not found.", ErrorCodes.ResourceNotFound);
            }

            current.IsActive = !current.IsActive;
            current.UpdatedAt = DateTimeOffset.UtcNow;

            var updated = await _categoryRepository.UpdateAsync(current, ct);
            if (updated == null)
            {
                return Result<CategoryDto>.Failure("Failed to update category.", ErrorCodes.OperationFailed);
            }

            return Result<CategoryDto>.Success(new CategoryDto
            {
                Id = updated.Id,
                Name = updated.Name,
                SizeGuideUrl = updated.SizeGuideUrl,
                Description = updated.Description,
                SortOrder = updated.SortOrder,
                IsActive = updated.IsActive,
                CreatedAt = updated.CreatedAt,
                UpdatedAt = updated.UpdatedAt
            });
        }
    }
}
