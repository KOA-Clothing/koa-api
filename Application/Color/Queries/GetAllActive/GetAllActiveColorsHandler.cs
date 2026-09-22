using Domain.Behaviors;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using Infrastructure.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Color.Queries.GetAllActive
{
    public class GetAllActiveColorsHandler : IRequestHandler<GetAllActiveColorsQuery, Result<List<ColorDto>>>
    {
        private readonly IUserContext _userContext;
        private readonly IColorRepository _colorRepository;

        public GetAllActiveColorsHandler(
            IUserContext userContext,
            IColorRepository colorRepository
            )
        {
            _userContext = userContext;
            _colorRepository = colorRepository;
        }

        public async Task<Result<List<ColorDto>>> Handle(GetAllActiveColorsQuery request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<List<ColorDto>>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var colors = await _colorRepository.GetAllActiveAsync(ct);
            var colorsList = colors.Select(c => new ColorDto
            {
                Id = c.Id,
                Name = c.Name,
                HexCode = c.HexCode,
                SwatchImageUrl = c.SwatchImageUrl,
                IsActive = c.IsActive,
                UpdatedAt = c.UpdatedAt,
                CreatedAt = c.CreatedAt
            }).ToList();

            return Result<List<ColorDto>>.Success(colorsList);
        }
    }
}
