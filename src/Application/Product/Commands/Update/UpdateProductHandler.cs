using Application.Product.Commands.Delete;
using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using Infrastructure.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Application.Product.Commands.Update
{
    public class UpdateProductHandler : IRequestHandler<UpdateProductCommand, Result<ProductDto>>
    {
        private readonly IUserContext _userContext;
        private readonly IProductRepository _productRepository;
        private readonly IAuditLogRepository _auditLogRepository;

        public UpdateProductHandler(
            IUserContext userContext,
            IProductRepository productRepository,
            IAuditLogRepository auditLogRepository
            )
        {
            _userContext = userContext;
            _productRepository = productRepository;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<Result<ProductDto>> Handle(UpdateProductCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<ProductDto>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var current = await _productRepository.GetByIdAsync(request.ProductId, ct);
            if (current == null)
            {
                return Result<ProductDto>.Failure("Product not found.", ErrorCodes.ResourceNotFound);
            }

            current.Name = request.Name;
            current.Description = request.Description;
            current.SizeGuide = request.SizeGuide;
            current.CostPrice = request.CostPrice;
            current.SellingPrice = request.SellingPrice;
            current.Material = request.Material;
            current.CareInstructions = request.CareInstructions;
            current.DiscountPercentage = request.DiscountPercentage;
            current.MetaTitle = request.MetaTitle;
            current.MetaDescription = request.MetaDescription;
            current.UpdatedAt = DateTimeOffset.UtcNow;

            var updated = await _productRepository.UpdateAsync(current, ct);
            if (updated == null)
            {
                return Result<ProductDto>.Failure("Product update failed.", ErrorCodes.OperationFailed);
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
                Action = AuditLogActions.ProductUpdated,
                EntityId = updated.Id,
                Values = auditLogValues,
                Description = $"Product {updated.Id} updated.",
                IpAddress = _userContext.GetClientIp(),
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<ProductDto>.Success(new ProductDto
            {
                Id = updated.Id,
                Name = updated.Name,
                Description = updated.Description,
                SizeGuide = updated.SizeGuide,
                CostPrice = updated.CostPrice,
                SellingPrice = updated.SellingPrice,
                Material = updated.Material,
                Designs = updated.ProductDesigns.Select(pd => new DesignDto
                {
                    Id = pd.Design.Id,
                    Name = pd.Design.Name,
                    Description = pd.Design.Description,
                    IsActive = pd.Design.IsActive,
                    CreatedAt = pd.Design.CreatedAt,
                    UpdatedAt = pd.Design.UpdatedAt
                }).ToList(),
                CareInstructions = updated.CareInstructions,
                DiscountPercentage = updated.DiscountPercentage,
                MetaDescription = updated.MetaDescription,
                MetaTitle = updated.MetaTitle,
                IsActive = updated.IsActive,
                CreatedAt = updated.CreatedAt,
                UpdatedAt = updated.UpdatedAt,
                AgeGroup = updated.AgeGroup,
                Category = new CategoryDto
                {
                    Id = updated.Category.Id,
                    Name = updated.Category.Name,
                    Description = updated.Category.Description,
                    SizeGuideUrl = updated.Category.SizeGuideUrl,
                    IsActive = updated.Category.IsActive,
                    SortOrder = updated.Category.SortOrder,
                    CreatedAt = updated.Category.CreatedAt,
                    UpdatedAt = updated.Category.UpdatedAt
                },
                Gender = updated.Gender,
                IsFeatured = updated.IsFeatured,
                Status = updated.Status
            });
        }
    }
}
