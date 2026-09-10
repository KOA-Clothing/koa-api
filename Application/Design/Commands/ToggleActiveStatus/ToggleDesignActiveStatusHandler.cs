using Application.Category.Commands.ToggleActiveStatus;
using Domain.Behaviors;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Design.Commands.ToggleActiveStatus
{
    public class ToggleDesignActiveStatusHandler : IRequestHandler<ToggleDesignActiveStatusCommand, Result<ToggleDesignActiveStatusResponse>>
    {
        private readonly IDesignRepository _designRepository;
        private readonly IUserContext _userContext;

        public ToggleDesignActiveStatusHandler(
            IUserContext userContext,
            IDesignRepository designRepository
            )
        {
            _userContext = userContext;
            _designRepository = designRepository;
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

            return Result<ToggleDesignActiveStatusResponse>.Success(new ToggleDesignActiveStatusResponse
            {
                Id = updated.Id,
                IsActive = updated.IsActive,
                UpdatedAt = updated.UpdatedAt
            });
        }
    }
}
