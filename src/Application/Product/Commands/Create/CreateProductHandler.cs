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
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Application.Product.Commands.Create
{
    public class CreateProductHandler : IRequestHandler<CreateProductCommand, Result<ProductDto>>
    {
        private readonly IUserContext _userContext;
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IAuditLogRepository _auditLogRepository;

        public CreateProductHandler(
            IUserContext userContext,
            IProductRepository productRepository,
            ICategoryRepository categoryRepository,
            IAuditLogRepository auditLogRepository
            )
        {
            _userContext = userContext;
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<Result<ProductDto>> Handle(CreateProductCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<ProductDto>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var category = await _categoryRepository.GetByIdAsync(request.CategoryId, ct);
            if (category == null)
            {
                return Result<ProductDto>.Failure("Category not found.", ErrorCodes.ResourceNotFound);
            }

            var product = await _productRepository.CreateAsync(new Domain.Entities.Product
            {
                Id = Guid.Empty,
                Name = request.Name,
                Description = request.Description,
                SizeGuide = request.SizeGuide,
                CostPrice = request.CostPrice,
                SellingPrice = request.SellingPrice,
                DiscountPercentage = request.DiscountPercentage,
                Material = request.Material,
                CareInstructions = request.CareInstructions,
                MetaTitle = request.MetaTitle,
                MetaDescription = request.MetaDescription,
                CreatedAt = DateTimeOffset.UtcNow,

                IsActive = false,
                AgeGroup = Domain.Enums.AgeGroup.Adult,
                Gender = Domain.Enums.Gender.Unisex,
                IsFeatured = false,
                Status = Domain.Enums.ProductStatus.Draft,
                CategoryId = category.Id,
            }, ct);

            if(product == null)
            {
                return Result<ProductDto>.Failure("Failed to create product.", ErrorCodes.OperationFailed);
            }

            // Audit Logs
            var auditLogValues = JsonSerializer.Serialize(new
            {
                Name = product.Name,
                Description = product.Description,
                CostPrice = product.CostPrice,
                SellingPrice = product.SellingPrice,
                CategoryId = product.CategoryId
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                Id = Guid.NewGuid(),
                ClerkUserId = clerkUserId,
                Action = AuditLogActions.ProductCreated,
                EntityId = product.Id,
                Values = auditLogValues,
                Description = $"Product {product.Id} created.",
                IpAddress = _userContext.GetClientIp(),
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<ProductDto>.Success(new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                SizeGuide = product.SizeGuide,
                CostPrice = product.CostPrice,
                Designs = product.ProductDesigns.Select(pd => new DesignDto
                {
                    Id = pd.Design.Id,
                    Name = pd.Design.Name,
                    Description = pd.Design.Description,
                    IsActive = pd.Design.IsActive,
                    CreatedAt = pd.Design.CreatedAt,
                    UpdatedAt = pd.Design.UpdatedAt
                }).ToList(),
                SellingPrice = product.SellingPrice,
                Material = product.Material,
                CareInstructions = product.CareInstructions,
                DiscountPercentage = product.DiscountPercentage,
                MetaDescription = product.MetaDescription,
                MetaTitle = product.MetaTitle,
                IsActive = product.IsActive,
                CreatedAt = product.CreatedAt,
                UpdatedAt = product.UpdatedAt,
                AgeGroup = product.AgeGroup,
                Category = new CategoryDto
                {
                    Id = product.Category.Id,
                    Name = product.Category.Name,
                    Description = product.Category.Description,
                    SizeGuideUrl = product.Category.SizeGuideUrl,
                    IsActive = product.Category.IsActive,
                    SortOrder = product.Category.SortOrder,
                    CreatedAt = product.Category.CreatedAt,
                    UpdatedAt = product.Category.UpdatedAt
                },
                Gender = product.Gender,
                IsFeatured = product.IsFeatured,
                Status = product.Status
            });
        }
    }
}
