using Application.Product.Commands.ChangeProductGender;
using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Application.Product.Commands.LinkDesign
{
    public class LinkDesignHandler : IRequestHandler<LinkDesignCommand, Result<LinkDesignResponse>>
    {
        private readonly IProductRepository _productRepository;
        private readonly IUserContext _userContext;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IDesignRepository _designRepository;

        public LinkDesignHandler(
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

        public async Task<Result<LinkDesignResponse>> Handle(LinkDesignCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<LinkDesignResponse>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var product = await _productRepository.GetByIdAsync(request.ProductId, ct);
            if (product == null)
            {
                return Result<LinkDesignResponse>.Failure("Product not found.", ErrorCodes.ResourceNotFound);
            }

            var design = await _designRepository.GetByIdAsync(request.DesignId, ct);
            if (design == null)
            {
                return Result<LinkDesignResponse>.Failure("Design not found.", ErrorCodes.ResourceNotFound);
            }

            var isLinked = await _productRepository.LinkDesignAsync(product.Id, design.Id, ct);

            if (isLinked == false)
            {
                return Result<LinkDesignResponse>.Failure("Failed to link design.", ErrorCodes.OperationFailed);
            }

            // Audit Logs
            var auditLogValues = JsonSerializer.Serialize(new
            {
                DesignName = design.Name,
                ProductName = product.Name,
                Linked = isLinked.ToString()
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                Id = Guid.NewGuid(),
                ClerkUserId = clerkUserId,
                Action = AuditLogActions.DesignLinked,
                EntityId = product.Id,
                Values = auditLogValues,
                Description = $"Product {product.Name} linked with {design.Id}",
                IpAddress = _userContext.GetClientIp(),
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<LinkDesignResponse>.Success(new LinkDesignResponse
            {
                ProductId = product.Id,
                DesignId = design.Id,
                Linked = isLinked
            });
        }
    }
}
