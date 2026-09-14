using Domain.Behaviors;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using Infrastructure.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Color.Commands.Create
{
    public class CreateColorHandler : IRequestHandler<CreateColorCommand, Result<ColorDto>>
    {
        private readonly IUserContext _userContext;
        private readonly IColorRepository _colorRepository;
        public CreateColorHandler(
            IUserContext userContext,
            IColorRepository colorRepository
            )
        {
            _userContext = userContext;
            _colorRepository = colorRepository;
        }

        public async Task<Result<ColorDto>> Handle(CreateColorCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<ColorDto>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var color = await _colorRepository.CreateAsync(new Domain.Entities.Color
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                SwatchImageUrl = request.SwatchImageUrl,
                HexCode = request.HexCode,
                IsActive = false,
                CreatedAt = DateTimeOffset.UtcNow
            });

            if (color == null)
            {
                return Result<ColorDto>.Failure("Failed to create color", ErrorCodes.OperationFailed);
            }

            return Result<ColorDto>.Success(new ColorDto
            {
                Id = color.Id,
                Name = color.Name,
                SwatchImageUrl = color.SwatchImageUrl,
                HexCode = color.HexCode,
                IsActive = color.IsActive,
                CreatedAt = color.CreatedAt,
                UpdatedAt = color.UpdatedAt
            });
        }
    }
}
