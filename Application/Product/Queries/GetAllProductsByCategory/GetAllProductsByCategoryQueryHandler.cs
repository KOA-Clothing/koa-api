using Domain.Behaviors;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Product.Queries.GetAllProducts
{
    public class GetAllProductsByCategoryQueryHandler : IRequestHandler<GetAllProductsByCategoryQuery, Result<List<ProductDto>>>
    {
        private readonly IUserContext _userContext;
        private readonly IProductRepository _productRepository;
        public GetAllProductsByCategoryQueryHandler(
            IUserContext userContext,
            IProductRepository productRepository
            )
        {
            _userContext = userContext;
            _productRepository = productRepository;
        }

        public async Task<Result<List<ProductDto>>> Handle(GetAllProductsByCategoryQuery request, CancellationToken cancellationToken)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<List<ProductDto>>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var products = await _productRepository.GetAllByCategoryIdAsync(request.CategoryId, cancellationToken);

            var productDtos = products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Category = new CategoryDto
                {
                    Id = p.Category.Id,
                    Name = p.Category.Name,
                    Description = p.Category.Description,
                    IsActive = p.Category.IsActive,
                    SizeGuideUrl = p.Category.SizeGuideUrl,
                    SortOrder = p.Category.SortOrder,
                    CreatedAt = p.Category.CreatedAt,
                    UpdatedAt = p.Category.UpdatedAt,
                },
                Designs = new List<DesignDto>(),
                AgeGroup = p.AgeGroup,
                SizeGuide = p.SizeGuide,
                CostPrice = p.CostPrice,
                SellingPrice = p.SellingPrice,
                Gender = p.Gender,
                Material = p.Material,
                CareInstructions = p.CareInstructions,
                DiscountPercentage = p.DiscountPercentage,
                IsFeatured = p.IsFeatured,
                IsActive = p.IsActive,
                Status = p.Status,
                MetaTitle = p.MetaTitle,
                MetaDescription = p.MetaDescription,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt
            }).ToList();

            return Result<List<ProductDto>>.Success(productDtos);
        }
    }
}
