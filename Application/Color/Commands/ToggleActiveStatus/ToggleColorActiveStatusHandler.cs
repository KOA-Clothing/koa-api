using Application.Design.Commands.ToggleActiveStatus;
using Domain.Behaviors;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Color.Commands.ToggleActiveStatus
{
    public class ToggleColorActiveStatusHandler : IRequestHandler<ToggleColorActiveStatusCommand, Result<ToggleColorActiveStatusResponse>>
    {
        private readonly IColorRepository _colorRepository;
        private readonly IUserContext _userContext;

        public ToggleColorActiveStatusHandler(
            IColorRepository colorRepository,
            IUserContext userContext
            )
        {
            _colorRepository = colorRepository;
            _userContext = userContext;
        }

        public async Task<Result<ToggleColorActiveStatusResponse>> Handle(ToggleColorActiveStatusCommand request, CancellationToken cancellationToken)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<ToggleColorActiveStatusResponse>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var current = await _colorRepository.GetByIdAsync(request.ColorId, cancellationToken);
            if (current == null)
            {
                return Result<ToggleColorActiveStatusResponse>.Failure("Color not found.", ErrorCodes.ResourceNotFound);
            }

            current.IsActive = !current.IsActive;
            current.UpdatedAt = DateTimeOffset.UtcNow;

            var updated = await _colorRepository.UpdateAsync(current, cancellationToken);
            if (updated == null)
            {
                return Result<ToggleColorActiveStatusResponse>.Failure("Failed to update color.", ErrorCodes.OperationFailed);
            }

            return Result<ToggleColorActiveStatusResponse>.Success(new ToggleColorActiveStatusResponse
            {
                Id = updated.Id,
                IsActive = updated.IsActive,
                UpdatedAt = updated.UpdatedAt
            });
        }
    }
}
