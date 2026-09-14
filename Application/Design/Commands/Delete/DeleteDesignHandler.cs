using Application.Category.Commands.Update;
using Domain.Behaviors;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Infrastructure.Services;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Design.Commands.Delete
{
    public class DeleteDesignHandler : IRequestHandler<DeleteDesignCommand, Result<DeleteDesignResponse>>
    {
        private readonly IUserContext _userContext;
        private readonly IDesignRepository _designRepository;

        public DeleteDesignHandler(
            IUserContext userContext,
            IDesignRepository designRepository
            )
        {
            _userContext = userContext;
            _designRepository = designRepository;
        }

        public async Task<Result<DeleteDesignResponse>> Handle(DeleteDesignCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<DeleteDesignResponse>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            // After implementing Products table,
            // we should check if there are any products associated with this category before allowing deletion.

            var current = await _designRepository.GetByIdAsync(request.DesignId, ct);
            if (current == null)
            {
                return Result<DeleteDesignResponse>.Failure("Design not found.", ErrorCodes.ResourceNotFound);
            }

            var deleted = await _designRepository.DeleteAsync(current, ct);
            if (deleted == null)
            {
                return Result<DeleteDesignResponse>.Failure("Failed to delete design.", ErrorCodes.OperationFailed);
            }

            return Result<DeleteDesignResponse>.Success(new DeleteDesignResponse
            {
                Id = deleted.Id,
                Name = deleted.Name,
                DeletedAt = deleted.DeletedAt
            });
        }
    }
}
