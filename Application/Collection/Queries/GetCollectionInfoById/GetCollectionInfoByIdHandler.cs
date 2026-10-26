using Domain.Behaviors;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using MediatR;

namespace Application.Collection.Queries.GetCollectionInfoById
{
    public class GetCollectionInfoByIdHandler : IRequestHandler<GetCollectionInfoByIdQuery, Result<CollectionDto>>
    {
        private readonly IUserContext _userContext;
        private readonly ICollectionRepository _collectionRepository;

        public GetCollectionInfoByIdHandler(
            IUserContext userContext,
            ICollectionRepository collectionRepository
            )
        {
            _userContext = userContext;
            _collectionRepository = collectionRepository;
        }

        public async Task<Result<CollectionDto>> Handle(GetCollectionInfoByIdQuery request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (string.IsNullOrEmpty(clerkUserId))
            {
                return Result<CollectionDto>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var collection = await _collectionRepository.GetByIdAsync(request.CollectionId, ct);
            if (collection == null)
            {
                return Result<CollectionDto>.Failure("Collection not found.", ErrorCodes.NotFound);
            }

            var itemCount = await _collectionRepository.GetItemCountAsync(request.CollectionId, ct);

            return Result<CollectionDto>.Success(new CollectionDto
            {
                Id = collection.Id,
                Name = collection.Name,
                Description = collection.Description ?? "",
                CoverImageUrl = collection.CoverImageUrl,
                IsActive = collection.IsActive,
                ItemCount = itemCount,
                CreatedAt = collection.CreatedAt,
                UpdatedAt = collection.UpdatedAt
            });
        }
    }
}
