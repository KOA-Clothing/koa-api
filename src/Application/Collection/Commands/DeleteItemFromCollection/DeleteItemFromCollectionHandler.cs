using Amazon.S3.Model;
using Application.Collection.Commands.DeleteCollection;
using Domain.Behaviors;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Application.Collection.Commands.DeleteItemFromCollection
{
    public class DeleteItemFromCollectionHandler : IRequestHandler<DeleteItemFromCollectionCommand, Result<DeleteItemFromCollectionResponse>>
    {
        private readonly IUserContext _userContext;
        private readonly ICollectionRepository _collectionRepository;
        private readonly IAuditLogRepository _auditLogRepository;

        public DeleteItemFromCollectionHandler(
            IUserContext userContext,
            ICollectionRepository collectionRepository,
            IAuditLogRepository auditLogRepository
            )
        {
            _userContext = userContext;
            _collectionRepository = collectionRepository;
            _auditLogRepository = auditLogRepository;
        }

        public async Task<Result<DeleteItemFromCollectionResponse>> Handle(DeleteItemFromCollectionCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<DeleteItemFromCollectionResponse>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var currentCollection = await _collectionRepository.GetByIdAsync(request.CollectionId, ct);

            if (currentCollection == null)
            {
                return Result<DeleteItemFromCollectionResponse>.Failure("Collection not found.", ErrorCodes.NotFound);
            }

            var deletedItem = await _collectionRepository.DeleteItemAsync(request.CollectionId, request.ProductId, ct);

            if (deletedItem == null)
            {
                return Result<DeleteItemFromCollectionResponse>.Failure("Item not found in the collection.", ErrorCodes.NotFound);
            }

            // Add a log
            var auditLogValues = JsonSerializer.Serialize(new
            {
                CollectionId = currentCollection.Id,
                CollectionName = currentCollection.Name,
                ProductId = deletedItem.Id,
                ProductName = deletedItem.Name,
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                ClerkUserId = clerkUserId,
                Action = AuditLogActions.ProductDeletedFromCollection,
                EntityId = deletedItem.Id,
                Values = auditLogValues,
                Description = $"Product {deletedItem.Id} deleted from collection {currentCollection.Id}.",
                IpAddress = _userContext.GetClientIp(),
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<DeleteItemFromCollectionResponse>.Success(new DeleteItemFromCollectionResponse
            {
                CollectionId = currentCollection.Id,
                ProductId = deletedItem.Id,
                DeletedAt = DateTimeOffset.UtcNow
            });
        }
    }
}
