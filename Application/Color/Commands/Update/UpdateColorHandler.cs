using Domain.Behaviors;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Color.Commands.Update
{
    public class UpdateColorHandler : IRequestHandler<UpdateColorCommand, Result<ColorDto>>
    {
        private readonly IColorRepository _colorRepository;
        private readonly IUserContext _userContext;
        private readonly ISupabaseStorageService _supabaseStorageService;
        public UpdateColorHandler(
            IUserContext userContext,
            IColorRepository colorRepository,
            ISupabaseStorageService supabaseStorageService
            )
        {
            _colorRepository = colorRepository;
            _userContext = userContext;
            _supabaseStorageService = supabaseStorageService;
        }

        public async Task<Result<ColorDto>> Handle(UpdateColorCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<ColorDto>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var current = await _colorRepository.GetByIdAsync(request.ColorId, ct);
            if (current == null)
            {
                return Result<ColorDto>.Failure("Color not found.", ErrorCodes.ResourceNotFound);
            }

            if (current.SwatchImageUrl != request.SwatchImageUrl && !string.IsNullOrEmpty(current.SwatchImageUrl))
            {
                await _supabaseStorageService.DeleteImageAsync(current.SwatchImageUrl, ct);
            }

            current.Name = request.Name;
            current.HexCode = request.HexCode;
            current.SwatchImageUrl = request.SwatchImageUrl;
            current.UpdatedAt = DateTimeOffset.UtcNow;

            var updated = await _colorRepository.UpdateAsync(current, ct);
            if (updated == null)
            {
                return Result<ColorDto>.Failure("Failed to update color.", ErrorCodes.OperationFailed);
            }

            return Result<ColorDto>.Success(new ColorDto
            {
                Id = updated.Id,
                Name = updated.Name,
                HexCode = updated.HexCode,
                SwatchImageUrl = updated.SwatchImageUrl,
                IsActive = updated.IsActive,
                CreatedAt = updated.CreatedAt,
                UpdatedAt = updated.UpdatedAt
            });
        }
    }
}
