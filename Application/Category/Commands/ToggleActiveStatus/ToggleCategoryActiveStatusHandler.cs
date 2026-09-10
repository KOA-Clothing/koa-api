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
    public class ToggleCategoryActiveStatusHandler : IRequestHandler<ToggleCategoryActiveStatusCommand, Result<ToggleCategoryActiveStatusResponse>>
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

            return Result<ToggleCategoryActiveStatusResponse>.Success(new ToggleCategoryActiveStatusResponse
            {
                Id = updated.Id,
                IsActive = updated.IsActive,
                UpdatedAt = updated.UpdatedAt
            });
        }
    }
}
