using Domain.Behaviors;
using Domain.Enums;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Product.Commands.ChangeProductStatus
{
    public class ChangeProductStatusHandler : IRequestHandler<ChangeProductStatusCommand, Result<ChangeProductStatusResponse>>
    {
        private readonly IProductRepository _productRepository;
        private readonly IUserContext _userContext;

        public ChangeProductStatusHandler(
            IProductRepository productRepository,
            IUserContext userContext
            )
        {
            _productRepository = productRepository;
            _userContext = userContext;
        }

        public async Task<Result<ChangeProductStatusResponse>> Handle(ChangeProductStatusCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<ChangeProductStatusResponse>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            if (!Enum.IsDefined(typeof(ProductStatus), request.NewProductStatus))
            {
                return Result<ChangeProductStatusResponse>.Failure("Invalid product status specified.", ErrorCodes.BadRequest);
            }

            var current = await _productRepository.GetByIdAsync(request.ProductId, ct);
            if (current == null)
            {
                return Result<ChangeProductStatusResponse>.Failure("Product not found.", ErrorCodes.ResourceNotFound);
            }

            current.Status = request.NewProductStatus;
            current.UpdatedAt = DateTimeOffset.UtcNow;

            var updated = await _productRepository.UpdateAsync(current, ct);
            if (updated == null)
            {
                return Result<ChangeProductStatusResponse>.Failure("Failed to update product.", ErrorCodes.OperationFailed);
            }

            return Result<ChangeProductStatusResponse>.Success(new ChangeProductStatusResponse
            {
                ProductId = updated.Id,
                NewProductStatus = updated.Status,
                UpdatedAt = updated.UpdatedAt
            });
        }
    }
}
