using Application.Product.Commands.ToggleActiveStatus;
using Domain.Behaviors;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Product.Commands.ToggleFeaturedstatus
{
    public class ToggleProductFeaturedStatusHandler : IRequestHandler<ToggleProductFeaturedStatusCommand, Result<ToggleProductFeaturedStatusResponse>>
    {
        private readonly IProductRepository _productRepository;
        private readonly IUserContext _userContext;

        public ToggleProductFeaturedStatusHandler(
            IProductRepository productRepository,
            IUserContext userContext
            )
        {
            _productRepository = productRepository;
            _userContext = userContext;
        }

        public async Task<Result<ToggleProductFeaturedStatusResponse>> Handle(ToggleProductFeaturedStatusCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<ToggleProductFeaturedStatusResponse>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var current = await _productRepository.GetByIdAsync(request.ProductId, ct);
            if (current == null)
            {
                return Result<ToggleProductFeaturedStatusResponse>.Failure("Product not found.", ErrorCodes.ResourceNotFound);
            }

            current.IsFeatured = !current.IsFeatured;
            current.UpdatedAt = DateTimeOffset.UtcNow;

            var updated = await _productRepository.UpdateAsync(current, ct);
            if (updated == null)
            {
                return Result<ToggleProductFeaturedStatusResponse>.Failure("Failed to update product.", ErrorCodes.OperationFailed);
            }

            return Result<ToggleProductFeaturedStatusResponse>.Success(new ToggleProductFeaturedStatusResponse
            {
                Id = updated.Id,
                IsFeatured = updated.IsFeatured,
                UpdatedAt = updated.UpdatedAt
            });
        }
    }
}
