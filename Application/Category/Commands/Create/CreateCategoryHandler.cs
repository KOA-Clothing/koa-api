using Domain.Behaviors;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Category.Commands.Create
{
    public class CreateCategoryHandler : IRequestHandler<CreateCategoryCommand, Result<CategoryDto>>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUserContext _userContext;

        public CreateCategoryHandler(
            ICategoryRepository categoryRepository,
            IUserContext userContext
            )
        {
            _categoryRepository = categoryRepository;
            _userContext = userContext;
        }

        public async Task<Result<CategoryDto>> Handle(CreateCategoryCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<CategoryDto>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var category = await _categoryRepository.CreateAsync(new Domain.Entities.Category
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                SizeGuideUrl = request.SizeGuideUrl,
                Description = request.Description,
                SortOrder = request.SortOrder,
                IsActive = false,
                CreatedAt = DateTimeOffset.UtcNow
            }, ct);

            if (category == null)
            {
                return Result<CategoryDto>.Failure("Failed to create category", ErrorCodes.OperationFailed);
            }

            return Result<CategoryDto>.Success(new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                SizeGuideUrl = category.SizeGuideUrl,
                SortOrder = category.SortOrder,
                IsActive = category.IsActive,
                CreatedAt = category.CreatedAt,
                UpdatedAt = category.UpdatedAt,
            });
        }
    }
}
