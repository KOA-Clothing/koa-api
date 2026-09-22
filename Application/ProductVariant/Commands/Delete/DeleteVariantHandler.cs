using Application.Product.Commands.Delete;
using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Infrastructure.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Application.ProductVariant.Commands.Delete
{
    public class DeleteVariantHandler : IRequestHandler<DeleteVariantCommand, Result<DeleteVariantResponse>>
    {
        private readonly IUserContext _userContext;
        private readonly IProductVariantRepository _productVariantRepository;
        private readonly IAuditLogRepository _auditLogRepository;

        public DeleteVariantHandler(
            IUserContext userContext,
            IProductVariantRepository productVariantRepository,
            IAuditLogRepository auditLogRepository
            )
        {
            _userContext = userContext;
            _productVariantRepository = productVariantRepository;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<Result<DeleteVariantResponse>> Handle(DeleteVariantCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<DeleteVariantResponse>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var current = await _productVariantRepository.GetByIdAsync(request.ProductId, ct);
            if (current == null)
            {
                return Result<DeleteVariantResponse>.Failure("Product variant not found.", ErrorCodes.ResourceNotFound);
            }

            var deleted = await _productVariantRepository.DeleteAsync(current, ct);
            if (deleted == null)
            {
                return Result<DeleteVariantResponse>.Failure("Failed to delete product variant.", ErrorCodes.OperationFailed);
            }

            // Audit Logs
            var auditLogValues = JsonSerializer.Serialize(new
            {
                ProductName = deleted.Product.Name,
                Size = deleted.Size,
                Color = deleted.Color.Name
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                Id = Guid.NewGuid(),
                ClerkUserId = clerkUserId,
                Action = AuditLogActions.ProductVariantDeleted,
                EntityId = deleted.Id,
                Values = auditLogValues,
                Description = $"Product variant {deleted.Id} deleted.",
                IpAddress = _userContext.GetClientIp(),
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<DeleteVariantResponse>.Success(new DeleteVariantResponse
            {
                VariantId = deleted.Id,
                DeletedAt = deleted.DeletedAt
            });
        }
    }
}
