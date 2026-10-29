using Domain.Behaviors;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using Infrastructure.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Color.Queries.GetPagedResult
{
    public class GetPagedColorsHandler : IRequestHandler<GetPagedColorsQuery, Result<PaginatedData<ColorDto>>>
    {
        private readonly IUserContext _userContext;
        private readonly IColorRepository _colorRepository;
        public GetPagedColorsHandler(
            IUserContext userContext,
            IColorRepository colorRepository
            )
        {
            _userContext = userContext;
            _colorRepository = colorRepository;
        }

        public async Task<Result<PaginatedData<ColorDto>>> Handle(GetPagedColorsQuery request, CancellationToken cancellationToken)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<PaginatedData<ColorDto>>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var (colors, totalCount) = await _colorRepository.GetPagedAsync(request.PageIndex, request.PageSize, request.search, request.filter, cancellationToken);
            var colorList = colors.Select(c => new ColorDto
            {
                Id = c.Id,
                Name = c.Name,
                HexCode = c.HexCode,
                SwatchImageUrl = c.SwatchImageUrl,
                IsActive = c.IsActive,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt,
            }).ToList();

            var paginatedData = new PaginatedData<ColorDto>(colorList, totalCount, request.PageIndex, request.PageSize);
            return Result<PaginatedData<ColorDto>>.Success(paginatedData);
        }
    }
}
