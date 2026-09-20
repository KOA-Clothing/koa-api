using Application.Category.Commands.ToggleActiveStatus;
using Domain.Behaviors;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Category.Queries.GetAllActive
{
    public class GetAllActiveCategoriesHandler : IRequestHandler<GetAllActiveCategoriesQuery, Result<List<CategoryDto>>>
    {
        private readonly IUserContext _userContext;
        private readonly ICategoryRepository _categoryRepository;
        public GetAllActiveCategoriesHandler(
            IUserContext userContext,
            ICategoryRepository categoryRepository
            )
        {
            _userContext = userContext;
            _categoryRepository = categoryRepository;
        }

        public async Task<Result<List<CategoryDto>>> Handle(GetAllActiveCategoriesQuery request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<List<CategoryDto>>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var categories = await _categoryRepository.GetAllActive(ct);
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

            return Result<List<CategoryDto>>.Success(categoryList);
        }
    }
}
