using Domain.Behaviors;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using Infrastructure.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Product.Queries.GetPagedResult
{
    public class GetPagedProductsHandler : IRequestHandler<GetPagedProductsQuery, Result<PaginatedData<ProductDto>>>
    {
        private readonly IUserContext _userContext;
        private readonly IProductRepository _productRepository;
        public GetPagedProductsHandler(
            IUserContext userContext,
            IProductRepository productRepository
            )
        {
            _userContext = userContext;
            _productRepository = productRepository;
        }

        public async Task<Result<PaginatedData<ProductDto>>> Handle(GetPagedProductsQuery request, CancellationToken cancellationToken)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<PaginatedData<ProductDto>>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var (products, totalCount) = await _productRepository.GetPagedAsync(request.PageIndex, request.PageSize, request.search, cancellationToken);
            var categoryList = products.Select(c => new ProductDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                Category = new CategoryDto
                {
                    Id = c.Category.Id,
                    Name = c.Category.Name,
                    Description = c.Category.Description,
                    IsActive = c.Category.IsActive,
                    SizeGuideUrl = c.Category.SizeGuideUrl,
                    SortOrder = c.Category.SortOrder,
                    CreatedAt = c.Category.CreatedAt,
                    UpdatedAt = c.Category.UpdatedAt,
                },
                Designs = c.ProductDesigns
                    .Where(pd => pd.DeletedAt == null && pd.Design != null && pd.Design.DeletedAt == null)
                    .Select(pd => new DesignDto
                    {
                        Id = pd.Design.Id,
                        Name = pd.Design.Name,
                        Description = pd.Design.Description,
                        IsActive = pd.Design.IsActive,
                        CreatedAt = pd.Design.CreatedAt,
                        UpdatedAt = pd.Design.UpdatedAt
                    }).ToList(),
                SizeGuide = c.SizeGuide,
                CostPrice = c.CostPrice,
                SellingPrice = c.SellingPrice,
                Gender = c.Gender,
                AgeGroup = c.AgeGroup,
                Material = c.Material,
                CareInstructions = c.CareInstructions,
                DiscountPercentage = c.DiscountPercentage,
                IsFeatured = c.IsFeatured,
                IsActive = c.IsActive,
                Status = c.Status,
                MetaTitle = c.MetaTitle,
                MetaDescription = c.MetaDescription,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt,
            }).ToList();

            var paginatedData = new PaginatedData<ProductDto>(categoryList, totalCount, request.PageIndex, request.PageSize);
            return Result<PaginatedData<ProductDto>>.Success(paginatedData);
        }
    }
}
