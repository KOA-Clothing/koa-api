using Application.Product.Commands.LinkDesign;
using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Application.Product.Commands.UnlinkDesign
{
    public class UnlinkDesignHandler : IRequestHandler<UnlinkDesignCommand, Result<UnlinkDesignResponse>>
    {
        private readonly IProductRepository _productRepository;
        private readonly IUserContext _userContext;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IDesignRepository _designRepository;

        public UnlinkDesignHandler(
            IProductRepository productRepository,
            IUserContext userContext,
            IAuditLogRepository auditLogRepository,
            IDesignRepository designRepository
            )
        {
            _productRepository = productRepository;
            _userContext = userContext;
            _auditLogRepository = auditLogRepository;
            _designRepository = designRepository;
        }

        public async Task<Result<UnlinkDesignResponse>> Handle(UnlinkDesignCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<UnlinkDesignResponse>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var product = await _productRepository.GetByIdAsync(request.ProductId, ct);
            if (product == null)
            {
                return Result<UnlinkDesignResponse>.Failure("Product not found.", ErrorCodes.ResourceNotFound);
            }

            var design = await _designRepository.GetByIdAsync(request.DesignId, ct);
            if (design == null)
            {
                return Result<UnlinkDesignResponse>.Failure("Design not found.", ErrorCodes.ResourceNotFound);
            }

            var isDesignLinked = await _productRepository.IsDesignLinkedAsync(product.Id, design.Id, ct);
            if (isDesignLinked == false)
            {
                return Result<UnlinkDesignResponse>.Failure("Design is not linked already", ErrorCodes.OperationFailed);
            }

            var isUnlinked = await _productRepository.UnlinkDesignAsync(product.Id, design.Id, ct);

            if (isUnlinked == false)
            {
                return Result<UnlinkDesignResponse>.Failure("Failed to unlink design.", ErrorCodes.OperationFailed);
            }

            // Audit Logs
            var auditLogValues = JsonSerializer.Serialize(new
            {
                DesignName = design.Name,
                ProductName = product.Name,
                Linked = isUnlinked.ToString()
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                Id = Guid.NewGuid(),
                ClerkUserId = clerkUserId,
                Action = AuditLogActions.DesignUnlinked,
                EntityId = product.Id,
                Values = auditLogValues,
                Description = $"Product {product.Name} unlinked with {design.Id}",
                IpAddress = _userContext.GetClientIp(),
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<UnlinkDesignResponse>.Success(new UnlinkDesignResponse
            {
                ProductId = product.Id,
                DesignId = design.Id,
                Linked = isUnlinked
            });
        }
    }
}
