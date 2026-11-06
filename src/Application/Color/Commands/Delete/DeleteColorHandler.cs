using Application.Design.Commands.Delete;
using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Infrastructure.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Application.Color.Commands.Delete
{
    public class DeleteColorHandler : IRequestHandler<DeleteColorCommand, Result<DeleteColorResponse>>
    {
        private readonly IColorRepository _colorRepository;
        private readonly IUserContext _userContext;
        private readonly IStorageService _supabaseStorageService;
        private readonly IAuditLogRepository _auditLogRepository;
        public DeleteColorHandler(
            IColorRepository colorRepository,
            IUserContext userContext,
            IStorageService supabaseStorageService,
            IAuditLogRepository auditLogRepository
            )
        {
            _userContext = userContext;
            _colorRepository = colorRepository;
            _supabaseStorageService = supabaseStorageService;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<Result<DeleteColorResponse>> Handle(DeleteColorCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<DeleteColorResponse>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            // After implementing Products table,
            // we should check if there are any products associated with this category before allowing deletion.

            var current = await _colorRepository.GetByIdAsync(request.ColorId, ct);
            if (current == null)
            {
                return Result<DeleteColorResponse>.Failure("Color not found.", ErrorCodes.ResourceNotFound);
            }

            var isAssociatedWithVariants = await _colorRepository.IsAssociatedWithNonDeletedVariants(current, ct);
            if (isAssociatedWithVariants)
            {
                return Result<DeleteColorResponse>.Failure("Cannot delete a color associated with product variants.", ErrorCodes.OperationFailed);
            }

            var deleted = await _colorRepository.DeleteAsync(current, ct);
            if (deleted == null)
            {
                return Result<DeleteColorResponse>.Failure("Failed to delete color.", ErrorCodes.OperationFailed);
            }

            if (!string.IsNullOrEmpty(deleted.SwatchImageUrl))
            {
                await _supabaseStorageService.DeleteImageAsync(deleted.SwatchImageUrl, ct);
            }

            // Add a log
            var auditLogValues = JsonSerializer.Serialize(new
            {
                Name = deleted.Name,
                HexCode = deleted.HexCode
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                ClerkUserId = clerkUserId,
                Action = AuditLogActions.ColorDeleted,
                EntityId = deleted.Id,
                Values = auditLogValues,
                Description = $"Color {deleted.Id} deleted.",
                IpAddress = _userContext.GetClientIp(),
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<DeleteColorResponse>.Success(new DeleteColorResponse
            {
                Id = deleted.Id,
                Name = deleted.Name,
                DeletedAt = deleted.DeletedAt
            });
        }
    }
}
