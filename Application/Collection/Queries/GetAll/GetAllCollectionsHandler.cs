using Domain.Behaviors;
using Domain.Interfaces;
using Domain.Interfaces.Repositories;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Collection.Queries.GetAll
{
    public class GetAllCollectionsHandler : IRequestHandler<GetAllCollectionsQuery, Result<PaginatedData<CollectionDto>>>
    {
        private readonly IUserContext _userContext;
        private readonly ICollectionRepository _collectionRepository;

        public GetAllCollectionsHandler(
            IUserContext userContext,
            ICollectionRepository collectionRepository
            )
        {
            _userContext = userContext;
            _collectionRepository = collectionRepository;
        }

        public async Task<Result<PaginatedData<CollectionDto>>> Handle(GetAllCollectionsQuery request, CancellationToken ct)
        {
            var clerkUserId = _userContext.GetClerkUserId();
            if (clerkUserId == string.Empty)
            {
                return Result<PaginatedData<CollectionDto>>.Failure("User is not authenticated.", ErrorCodes.Unauthorized);
            }

            var (collections, totalCount) = await _collectionRepository.GetPagedAsync(request.PageIndex, request.PageSize, request.Search, ct);

            var collectionDtos = collections.Select(c => new CollectionDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description ?? "",
                CoverImageUrl = c.CoverImageUrl,
                IsActive = c.IsActive,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt
            }).ToList();

            var paginatedData = new PaginatedData<CollectionDto>(collectionDtos, totalCount, request.PageIndex, request.PageSize);
            return Result<PaginatedData<CollectionDto>>.Success(paginatedData);
        }
    }
}
