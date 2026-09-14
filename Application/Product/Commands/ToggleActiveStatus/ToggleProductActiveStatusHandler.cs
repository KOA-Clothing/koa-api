using Application.Category.Commands.ToggleActiveStatus;
using Domain.Behaviors;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Infrastructure.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Product.Commands.ToggleActiveStatus
{
    public class ToggleProductActiveStatusHandler : IRequestHandler<ToggleProductActiveStatusCommand, Result<ToggleProductActiveStatusResponse>>
    {
        private readonly IProductRepository _productRepository;
        private readonly IUserContext _userContext;

        public ToggleProductActiveStatusHandler(
            IProductRepository productRepository,
            IUserContext userContext
            )
        {
            _productRepository = productRepository;
            _userContext = userContext;
        }

        public async Task<Result<ToggleProductActiveStatusResponse>> Handle(ToggleProductActiveStatusCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<ToggleProductActiveStatusResponse>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var current = await _productRepository.GetByIdAsync(request.ProductId, ct);
            if (current == null)
            {
                return Result<ToggleProductActiveStatusResponse>.Failure("Product not found.", ErrorCodes.ResourceNotFound);
            }

            current.IsActive = !current.IsActive;
            current.UpdatedAt = DateTimeOffset.UtcNow;

            var updated = await _productRepository.UpdateAsync(current, ct);
            if (updated == null)
            {
                return Result<ToggleProductActiveStatusResponse>.Failure("Failed to update product.", ErrorCodes.OperationFailed);
            }

            return Result<ToggleProductActiveStatusResponse>.Success(new ToggleProductActiveStatusResponse
            {
                Id = updated.Id,
                IsActive = updated.IsActive,
                UpdatedAt = updated.UpdatedAt
            });
        }
    }
}
