using Application.Collection.Commands.DeleteCollection;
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

namespace Application.Collection.Commands.AddItemToCollection
{
    public class AddItemToCollectionHandler : IRequestHandler<AddItemToCollectionCommand, Result<AddItemToCollectionResponse>>
    {
        private readonly ICollectionRepository _collectionRepository;
        private readonly IUserContext _userContext;
        private readonly IProductRepository _productRepository;
        private readonly IAuditLogRepository _auditLogRepository;

        public AddItemToCollectionHandler(
            ICollectionRepository collectionRepository, 
            IUserContext userContext,
            IProductRepository productRepository,
            IAuditLogRepository auditLogRepository
            )
        {
            _collectionRepository = collectionRepository;
            _userContext = userContext;
            _productRepository = productRepository;
            _auditLogRepository = auditLogRepository;
        }
        public async Task<Result<AddItemToCollectionResponse>> Handle(AddItemToCollectionCommand request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<AddItemToCollectionResponse>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var collection = await _collectionRepository.GetByIdAsync(request.CollectionId, ct);

            if (collection == null)
            {
                return Result<AddItemToCollectionResponse>.Failure("Collection not found.", ErrorCodes.NotFound);
            }

            var product = await _productRepository.GetByIdAsync(request.ProductId, ct);

            if (product == null)
            {
                return Result<AddItemToCollectionResponse>.Failure("Product not found.", ErrorCodes.NotFound);
            }

            var productCollection = await _collectionRepository.AddItemToCollectionAsync(collection.Id, product.Id, ct);

            if (productCollection == null)
            {
                return Result<AddItemToCollectionResponse>.Failure("Failed to add product to collection.", ErrorCodes.OperationFailed);
            }

            // Add a log
            var auditLogValues = JsonSerializer.Serialize(new
            {
                CollectionId = productCollection.CollectionId,
                ProductId = productCollection.ProductId,
            });

            await _auditLogRepository.AddAsync(new AuditLog
            {
                ClerkUserId = clerkUserId,
                Action = AuditLogActions.ProductAddedToCollection,
                EntityId = productCollection.Id,
                Values = auditLogValues,
                Description = $"Product {product.Id} added to collection {collection.Id}.",
                IpAddress = _userContext.GetClientIp(),
                CreatedAt = DateTimeOffset.UtcNow,
            }, ct);

            return Result<AddItemToCollectionResponse>.Success(new AddItemToCollectionResponse
            {
                CollectionId = productCollection.CollectionId,
                ProductId = productCollection.ProductId,
                CreatedAt = productCollection.CreatedAt
            });
        }
    }
}
