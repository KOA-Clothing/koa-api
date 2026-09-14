using Application.Product.Commands.ToggleActiveStatus;
using Domain.Behaviors;
using Domain.Enums;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Product.Commands.ChangeProductGender
{
    public class ChangeProductGenderHandler : IRequestHandler<ChangeProductGenderCommand, Result<ChangeProductGenderResponse>>
    {
        private readonly IProductRepository _productRepository;
        private readonly IUserContext _userContext;

        public ChangeProductGenderHandler(
            IProductRepository productRepository,
            IUserContext userContext
            )
        {
            _productRepository = productRepository;
            _userContext = userContext;
        }

        public async Task<Result<ChangeProductGenderResponse>> Handle(ChangeProductGenderCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<ChangeProductGenderResponse>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            if (!Enum.IsDefined(typeof(Gender), request.NewGender))
            {
                return Result<ChangeProductGenderResponse>.Failure("Invalid gender specified.", ErrorCodes.BadRequest);
            }

            var current = await _productRepository.GetByIdAsync(request.ProductId, ct);
            if (current == null)
            {
                return Result<ChangeProductGenderResponse>.Failure("Product not found.", ErrorCodes.ResourceNotFound);
            }

            current.Gender = request.NewGender;
            current.UpdatedAt = DateTimeOffset.UtcNow;

            var updated = await _productRepository.UpdateAsync(current, ct);
            if (updated == null)
            {
                return Result<ChangeProductGenderResponse>.Failure("Failed to update product.", ErrorCodes.OperationFailed);
            }

            return Result<ChangeProductGenderResponse>.Success(new ChangeProductGenderResponse
            {
                ProductId = updated.Id,
                NewGender = updated.Gender,
                UpdatedAt = updated.UpdatedAt
            });
        }
    }
}
