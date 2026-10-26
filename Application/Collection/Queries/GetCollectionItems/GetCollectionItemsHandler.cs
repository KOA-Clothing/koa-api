using Domain.Behaviors;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Collection.Queries.GetCollectionItems
{
    public class GetCollectionItemsHandler : IRequestHandler<GetCollectionItemsQuery, Result<List<CollectionItemDto>>>
    {
        private readonly IUserContext _userContext;
        private readonly ICollectionRepository _collectionRepository;

        public GetCollectionItemsHandler(
            IUserContext userContext,
            ICollectionRepository collectionRepository
            )
        {
            _userContext = userContext;
            _collectionRepository = collectionRepository;
        }

        public async Task<Result<List<CollectionItemDto>>> Handle(GetCollectionItemsQuery request, CancellationToken cancellationToken)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (string.IsNullOrEmpty(clerkUserId))
            {
                return Result<List<CollectionItemDto>>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var collectionItems = await _collectionRepository.GetCollectionItemsAsync(request.CollectionId, cancellationToken);

            var dtos = collectionItems.Select(pc => new CollectionItemDto
            {
                Id = pc.Id,
                CollectionId = pc.CollectionId,
                ProductId = pc.ProductId,
                CreatedAt = pc.CreatedAt,
                Product = new ProductDto
                {
                    Id = pc.Product.Id,
                    Name = pc.Product.Name,
                    Description = pc.Product.Description,
                    SizeGuide = pc.Product.SizeGuide,
                    CostPrice = pc.Product.CostPrice,
                    SellingPrice = pc.Product.SellingPrice,
                    Gender = pc.Product.Gender,
                    AgeGroup = pc.Product.AgeGroup,
                    Material = pc.Product.Material,
                    CareInstructions = pc.Product.CareInstructions,
                    DiscountPercentage = pc.Product.DiscountPercentage,
                    IsFeatured = pc.Product.IsFeatured,
                    IsActive = pc.Product.IsActive,
                    Status = pc.Product.Status,
                    MetaTitle = pc.Product.MetaTitle,
                    MetaDescription = pc.Product.MetaDescription,
                    CreatedAt = pc.Product.CreatedAt,
                    UpdatedAt = pc.Product.UpdatedAt,
                    Category = pc.Product.Category == null ? null! : new CategoryDto
                    {
                        Id = pc.Product.Category.Id,
                        Name = pc.Product.Category.Name,
                        Description = pc.Product.Category.Description,
                        SizeGuideUrl = pc.Product.Category.SizeGuideUrl,
                        IsActive = pc.Product.Category.IsActive,
                        SortOrder = pc.Product.Category.SortOrder,
                        CreatedAt = pc.Product.Category.CreatedAt,
                        UpdatedAt = pc.Product.Category.UpdatedAt
                    },
                    Designs = pc.Product.ProductDesigns
                        .Where(pd => pd.Design != null)
                        .Select(pd => new DesignDto
                        {
                            Id = pd.Design.Id,
                            Name = pd.Design.Name,
                            Description = pd.Design.Description,
                            IsActive = pd.Design.IsActive,
                            CreatedAt = pd.Design.CreatedAt,
                            UpdatedAt = pd.Design.UpdatedAt
                        })
                        .ToList()
                }
            }).ToList();

            return Result<List<CollectionItemDto>>.Success(dtos);
        }
    }
}
