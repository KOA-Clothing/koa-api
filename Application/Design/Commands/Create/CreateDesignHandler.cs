using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Design.Commands.Create
{
    public class CreateDesignHandler : IRequestHandler<CreateDesignCommand, Result<DesignDto>>
    {
        private readonly IUserContext _userContext;
        private readonly IDesignRepository _designRepository;
        public CreateDesignHandler(
            IUserContext userContext,
            IDesignRepository designRepository
            )
        {
            _userContext = userContext;
            _designRepository = designRepository;
        }

        public async Task<Result<DesignDto>> Handle(CreateDesignCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<DesignDto>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var design = await _designRepository.CreateAsync(new Domain.Entities.Design
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Description = request.Description,
                IsActive = false,
                CreatedAt = DateTimeOffset.UtcNow
            });

            if(design == null)
            {
                return Result<DesignDto>.Failure("Failed to create design", ErrorCodes.OperationFailed);
            }

            return Result<DesignDto>.Success(new DesignDto
            {
                Id = design.Id,
                Name = design.Name,
                Description = design.Description,
                IsActive = design.IsActive,
                CreatedAt = design.CreatedAt,
                UpdatedAt = design.UpdatedAt
            });
        }
    }
}
