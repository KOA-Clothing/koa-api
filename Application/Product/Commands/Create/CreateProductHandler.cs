using Application.Product.Commands.Delete;
using Domain.Behaviors;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Application.Product.Commands.Create
{
    public class CreateProductHandler : IRequestHandler<CreateProductCommand, Result<ProductDto>>
    {
        private readonly IUserContext _userContext;
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;

        public CreateProductHandler(
            IUserContext userContext,
            IProductRepository productRepository,
            ICategoryRepository categoryRepository
            )
        {
            _userContext = userContext;
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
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

            return Result<ProductDto>.Success(new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                SizeGuide = product.SizeGuide,
                CostPrice = product.CostPrice,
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
