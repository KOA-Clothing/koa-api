using Domain.Behaviors;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using Infrastructure.Services;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Design.Commands.Update
{
    public class UpdateDesignHandler : IRequestHandler<UpdateDesignCommand, Result<DesignDto>>
    {
        private readonly IUserContext _userContext;
        private readonly IDesignRepository _designRepository;
        public UpdateDesignHandler(
            IUserContext userContext,
            IDesignRepository designRepository
            )
        {
            _userContext = userContext;
            _designRepository = designRepository;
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
