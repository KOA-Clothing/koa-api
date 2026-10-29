using Application.Product.Commands.ToggleActiveStatus;
using Domain.Behaviors;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Infrastructure.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Application.Product.Commands.ChangeProductGender
{
    public class ChangeProductGenderHandler : IRequestHandler<ChangeProductGenderCommand, Result<ChangeProductGenderResponse>>
    {
        private readonly IProductRepository _productRepository;
        private readonly IUserContext _userContext;
        private readonly IAuditLogRepository _auditLogRepository;

        public ChangeProductGenderHandler(
            IProductRepository productRepository,
            IUserContext userContext,
            IAuditLogRepository auditLogRepository
            )
        {
            _productRepository = productRepository;
            _userContext = userContext;
            _auditLogRepository = auditLogRepository;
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

            // Audit Logs
            var auditLogValues = JsonSerializer.Serialize(new
            {
                Name = updated.Name,
                Description = updated.Description,
                CostPrice = updated.CostPrice,
                SellingPrice = updated.SellingPrice,
                CategoryId = updated.CategoryId
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                Id = Guid.NewGuid(),
                ClerkUserId = clerkUserId,
                Action = AuditLogActions.ProductGenderChanged,
                EntityId = updated.Id,
                Values = auditLogValues,
                Description = $"Product {updated.Id} gender changed.",
                IpAddress = _userContext.GetClientIp(),
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<ChangeProductGenderResponse>.Success(new ChangeProductGenderResponse
            {
                ProductId = updated.Id,
                NewGender = updated.Gender,
                UpdatedAt = updated.UpdatedAt
            });
        }
    }
}
