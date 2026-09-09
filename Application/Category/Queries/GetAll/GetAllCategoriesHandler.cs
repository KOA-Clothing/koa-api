using Domain.Behaviors;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Category.Queries.GetAll
{
    public class GetAllCategoriesHandler : IRequestHandler<GetAllCategoriesQuery, Result<PaginatedData<CategoryDto>>>
    {
        private readonly IUserContext _userContext;
        private readonly ICategoryRepository _categoryRepository;

        public GetAllCategoriesHandler(
            IUserContext userContext,
            ICategoryRepository categoryRepository
            )
        {
            _userContext = userContext;
            _categoryRepository = categoryRepository;
        }

        public async Task<Result<PaginatedData<CategoryDto>>> Handle(GetAllCategoriesQuery request, CancellationToken cancellationToken)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if(clerkUserId == string.Empty)
            {
                return Result<PaginatedData<CategoryDto>>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var (categories, totalCount) = await _categoryRepository.GetPagedAsync(request.PageIndex, request.PageSize, cancellationToken);
            var categoryList = categories.Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                SizeGuideUrl = c.SizeGuideUrl,
                IsActive = c.IsActive,
                SortOrder = c.SortOrder,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt
            }).ToList();

            var paginatedData = new PaginatedData<CategoryDto>(categoryList, totalCount, request.PageIndex, request.PageSize);
            return Result<PaginatedData<CategoryDto>>.Success(paginatedData);
        }
    }
}
