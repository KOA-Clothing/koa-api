using Domain.Behaviors;
using Domain.Interfaces.Repositories;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Catalogue.Queries.GetAllCollections
{
    public class GetCollectionsHandler : IRequestHandler<GetCollectionsQuery, Result<List<CollectionDto>>>
    {
        private readonly ICatalogueRepository _catalogueRepository;
        public GetCollectionsHandler(ICatalogueRepository catalogueRepository)
        {
            _catalogueRepository = catalogueRepository;
        }

        public async Task<Result<List<CollectionDto>>> Handle(GetCollectionsQuery request, CancellationToken ct)
        {
            var collections = await _catalogueRepository.GetAllCollectionsAsync(ct);

            var dtos = collections.Select(c => new CollectionDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description ?? string.Empty,
                CoverImageUrl = c.CoverImageUrl,
                IsActive = c.IsActive,
                ItemCount = c.ProductCollections?.Count ?? 0,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt
            }).ToList();

            return Result<List<CollectionDto>>.Success(dtos);
        }
    }
}
