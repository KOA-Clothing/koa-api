using Application.Collection.Commands.ToggleCollectionActiveStatus;
using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Application.Collection.Commands.Update
{
    public class UpdateCollectionHandler : IRequestHandler<UpdateCollectionCommand, Result<CollectionDto>>
    {
        private readonly IUserContext _userContext;
        private readonly ICollectionRepository _collectionRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IStorageService _storageService;

        public UpdateCollectionHandler(
            IUserContext userContext,
            ICollectionRepository collectionRepository,
            IAuditLogRepository auditLogRepository,
            IStorageService storageService
            )
        {
            _userContext = userContext;
            _collectionRepository = collectionRepository;
            _auditLogRepository = auditLogRepository;
            _storageService = storageService;
        }

        public async Task<Result<CollectionDto>> Handle(UpdateCollectionCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<CollectionDto>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var current = await _collectionRepository.GetByIdAsync(request.CollectionId, ct);

            if (current == null)
            {
                return Result<CollectionDto>.Failure("Collection not found.", ErrorCodes.NotFound);
            }

            if (current.CoverImageUrl != request.CoverImageUrl && !string.IsNullOrEmpty(current.CoverImageUrl))
            {
                await _storageService.DeleteImageAsync(current.CoverImageUrl, ct);
            }

            current.Name = request.Name;
            current.Description = request.Description;
            current.CoverImageUrl = request.CoverImageUrl;
            current.UpdatedAt = DateTimeOffset.UtcNow;

            var updated = await _collectionRepository.UpdateAsync(current, ct);
            if (updated == null)
            {
                return Result<CollectionDto>.Failure("Failed to update collection.", ErrorCodes.OperationFailed);
            }

            // Add a log
            var auditLogValues = JsonSerializer.Serialize(new
            {
                Name = updated.Name,
                Description = updated.Description,
                CoverImageUrl = updated.CoverImageUrl
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                ClerkUserId = clerkUserId,
                Action = AuditLogActions.CollectionUpdated,
                EntityId = updated.Id,
                Values = auditLogValues,
                Description = $"Collection {updated.Id} updated.",
                IpAddress = _userContext.GetClientIp(),
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<CollectionDto>.Success(new CollectionDto
            {
                Id = updated.Id,
                Name = updated.Name,
                Description = updated.Description ?? "",
                CoverImageUrl = updated.CoverImageUrl,
                IsActive = updated.IsActive,
                CreatedAt = updated.CreatedAt,
                UpdatedAt = updated.UpdatedAt
            });
        }
    }
}
