using Domain.Behaviors;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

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

            var category = await _productRepository.GetByIdAsync(request.CategoryId, ct);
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
        }
    }
}
