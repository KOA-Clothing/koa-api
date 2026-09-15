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

namespace Application.Product.Commands.ChangeProductStatus
{
    public class ChangeProductStatusHandler : IRequestHandler<ChangeProductStatusCommand, Result<ChangeProductStatusResponse>>
    {
        private readonly IProductRepository _productRepository;
        private readonly IUserContext _userContext;
        private readonly IAuditLogRepository _auditLogRepository;

        public ChangeProductStatusHandler(
            IProductRepository productRepository,
            IUserContext userContext,
            IAuditLogRepository auditLogRepository
            )
        {
            _productRepository = productRepository;
            _userContext = userContext;
            _auditLogRepository = auditLogRepository;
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
                Action = AuditLogActions.ProductStatusChanged,
                EntityId = updated.Id,
                Values = auditLogValues,
                Description = $"Product {updated.Id} status changed.",
                IpAddress = _userContext.GetClientIp(),
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<ChangeProductStatusResponse>.Success(new ChangeProductStatusResponse
            {
                ProductId = updated.Id,
                NewProductStatus = updated.Status,
                UpdatedAt = updated.UpdatedAt
            });
        }
    }
}
