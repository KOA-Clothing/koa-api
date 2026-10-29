using Application.Product.Commands.ChangeProductGender;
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

namespace Application.Product.Commands.ChangeProductAgeGroup
{
    public class ChangeProductAgeGroupHandler : IRequestHandler<ChangeProductAgeGroupCommand, Result<ChangeProductAgeGroupResponse>>
    {
        private readonly IUserContext _userContext;
        private readonly IProductRepository _productRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        public ChangeProductAgeGroupHandler(
            IUserContext userContext,
            IProductRepository productRepository,
            IAuditLogRepository auditLogRepository
            )
        {
            _userContext = userContext;
            _productRepository = productRepository;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<Result<ChangeProductAgeGroupResponse>> Handle(ChangeProductAgeGroupCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<ChangeProductAgeGroupResponse>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            if (!Enum.IsDefined(typeof(AgeGroup), request.NewAgeGroup))
            {
                return Result<ChangeProductAgeGroupResponse>.Failure("Invalid gender specified.", ErrorCodes.BadRequest);
            }

            var current = await _productRepository.GetByIdAsync(request.ProductId, ct);
            if (current == null)
            {
                return Result<ChangeProductAgeGroupResponse>.Failure("Product not found.", ErrorCodes.ResourceNotFound);
            }

            current.AgeGroup = request.NewAgeGroup;
            current.UpdatedAt = DateTimeOffset.UtcNow;

            var updated = await _productRepository.UpdateAsync(current, ct);
            if (updated == null)
            {
                return Result<ChangeProductAgeGroupResponse>.Failure("Failed to update product.", ErrorCodes.OperationFailed);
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
                Action = AuditLogActions.ProductAgeGroupChanged,
                EntityId = updated.Id,
                Values = auditLogValues,
                Description = $"Product {updated.Id} age group changed.",
                IpAddress = _userContext.GetClientIp(),
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<ChangeProductAgeGroupResponse>.Success(new ChangeProductAgeGroupResponse
            {
                ProductId = updated.Id,
                NewAgeGroup = updated.AgeGroup,
                UpdatedAt = updated.UpdatedAt
            });
        }
    }
}
