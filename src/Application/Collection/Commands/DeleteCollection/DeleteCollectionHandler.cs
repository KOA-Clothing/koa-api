using Application.Collection.Commands.ToggleCollectionActiveStatus;
using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Infrastructure.Services;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Application.Collection.Commands.DeleteCollection
{
    public class DeleteCollectionHandler : IRequestHandler<DeleteCollectionCommand, Result<DeleteCollectionResponse>>
    {
        private readonly IUserContext _userContext;
        private readonly ICollectionRepository _collectionRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IStorageService _storageService;

        public DeleteCollectionHandler(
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

        public async Task<Result<DeleteCollectionResponse>> Handle(DeleteCollectionCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<DeleteCollectionResponse>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var current = await _collectionRepository.GetByIdAsync(request.CollectionId, ct);

            if (current == null)
            {
                return Result<DeleteCollectionResponse>.Failure("Collection not found.", ErrorCodes.NotFound);
            }

            var deleted = await _collectionRepository.DeleteCollectionAsync(request.CollectionId, ct);
            
            if (deleted == null)
            {
                return Result<DeleteCollectionResponse>.Failure("Failed to delete collection.", ErrorCodes.OperationFailed);
            }

            if (!string.IsNullOrEmpty(current.CoverImageUrl))
            {
                await _storageService.DeleteImageAsync(current.CoverImageUrl, ct);
            }

            // Add a log
            var auditLogValues = JsonSerializer.Serialize(new
            {
                Name = deleted.Name,
                Description = deleted.Description,
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                ClerkUserId = clerkUserId,
                Action = AuditLogActions.CollectionDeleted,
                EntityId = deleted.Id,
                Values = auditLogValues,
                Description = $"Collection {deleted.Id} deleted.",
                IpAddress = _userContext.GetClientIp(),
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<DeleteCollectionResponse>.Success(new DeleteCollectionResponse
            {
                CollectionId = deleted.Id, 
                DeletedAt = DateTimeOffset.UtcNow
            });
        }
    }
}
