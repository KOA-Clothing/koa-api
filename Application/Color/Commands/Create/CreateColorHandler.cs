using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using Infrastructure.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Application.Color.Commands.Create
{
    public class CreateColorHandler : IRequestHandler<CreateColorCommand, Result<ColorDto>>
    {
        private readonly IUserContext _userContext;
        private readonly IColorRepository _colorRepository;
        private readonly IAuditLogRepository _auditLogRepository;

        public CreateColorHandler(
            IUserContext userContext,
            IColorRepository colorRepository,
            IAuditLogRepository auditLogRepository
            )
        {
            _userContext = userContext;
            _colorRepository = colorRepository;
            _auditLogRepository = auditLogRepository;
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

            // Add a log
            var auditLogValues = JsonSerializer.Serialize(new
            {
                Name = color.Name,
                HexCode = color.HexCode,
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                ClerkUserId = clerkUserId,
                Action = AuditLogActions.NewColorCreated,
                EntityId = color.Id,
                Values = auditLogValues,
                Description = $"New color {color.Id} creted.",
                IpAddress = _userContext.GetClientIp(),
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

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
