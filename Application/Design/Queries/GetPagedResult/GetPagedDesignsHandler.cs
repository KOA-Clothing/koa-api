using Domain.Behaviors;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Design.Queries.GetPagedResult
{
    public class GetPagedDesignsHandler : IRequestHandler<GetPagedDesignsQuery, Result<PaginatedData<DesignDto>>>
    {
        private readonly IUserContext _userContext;
        private readonly IDesignRepository _designRepository;
        public GetPagedDesignsHandler(
            IUserContext userContext,
            IDesignRepository designRepository
            )
        {
            _userContext = userContext;
            _designRepository = designRepository;
        }

        public async Task<Result<PaginatedData<DesignDto>>> Handle(GetPagedDesignsQuery request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<PaginatedData<DesignDto>>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var (designs, totalCount) = await _designRepository.GetPagedAsync(request.PageIndex, request.PageSize, request.search, request.filter, ct);
            var categoryList = designs.Select(c => new DesignDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                IsActive = c.IsActive,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt,
            }).ToList();

            var paginatedData = new PaginatedData<DesignDto>(categoryList, totalCount, request.PageIndex, request.PageSize);
            return Result<PaginatedData<DesignDto>>.Success(paginatedData);
        }
    }
}
