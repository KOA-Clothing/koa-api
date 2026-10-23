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

namespace Application.Collection.Commands.Create
{
    public class CreateCollectionHandler : IRequestHandler<CreateCollectionCommand, Result<CollectionDto>>
    {
        private readonly IUserContext _userContext;
        private readonly ICollectionRepository _collectionRepository;
        private readonly IAuditLogRepository _auditLogRepository;

        public CreateCollectionHandler(
            IUserContext userContext,
            ICollectionRepository collectionRepository,
            IAuditLogRepository auditLogRepository
            )
        {
            _userContext = userContext;
            _collectionRepository = collectionRepository;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<Result<CollectionDto>> Handle(CreateCollectionCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<CollectionDto>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var collection = await _collectionRepository.CreateAsync(new Domain.Entities.Collection
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Description = request.Description,
                CoverImageUrl = request.ImageUrl,
                IsActive = false,
                CreatedAt = DateTimeOffset.UtcNow,
            });

            if (collection == null)
            {
                return Result<CollectionDto>.Failure("Failed to create collection.", ErrorCodes.OperationFailed);
            }

            // Add a log
            var auditLogValues = JsonSerializer.Serialize(new
            {
                Name = collection.Name,
                Description = collection.Description,
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                ClerkUserId = clerkUserId,
                Action = AuditLogActions.CollectionCreated,
                EntityId = collection.Id,
                Values = auditLogValues,
                Description = $"New collection {collection.Id} created.",
                IpAddress = _userContext.GetClientIp(),
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<CollectionDto>.Success(new CollectionDto
            {
                Id = collection.Id,
                Name = collection.Name,
                Description = collection.Description ?? "",
                CoverImageUrl = collection.CoverImageUrl,
                IsActive = collection.IsActive,
                CreatedAt = collection.CreatedAt,
                UpdatedAt = collection.UpdatedAt
            });
        }
    }
}
