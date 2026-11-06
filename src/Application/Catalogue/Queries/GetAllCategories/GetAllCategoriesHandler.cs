using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces.Repositories;
using Domain.Models;
using Infrastructure.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Catalogue.Queries.GetAllCategories
{
    public class GetAllCategoriesHandler : IRequestHandler<GetAllCategoriesQuery, Result<PaginatedData<CategoryDto>>>
    {
        private readonly ICatalogueRepository _catalogueRepository;
        public GetAllCategoriesHandler(
            ICatalogueRepository catalogueRepository
            )
        {
            _catalogueRepository = catalogueRepository;
        }

        public async Task<Result<PaginatedData<CategoryDto>>> Handle(GetAllCategoriesQuery request, CancellationToken cancellationToken)
        {
            var (categories, totalCount) = await _catalogueRepository.GetCategoriesAsync(request.pageIndex, request.pageSize, cancellationToken);

            var dtos = categories.Select(c => new CategoryDto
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

            var paginatedData = new PaginatedData<CategoryDto>(dtos, totalCount, request.pageIndex, request.pageSize);
            return Result<PaginatedData<CategoryDto>>.Success(paginatedData);
        }
    }
}
