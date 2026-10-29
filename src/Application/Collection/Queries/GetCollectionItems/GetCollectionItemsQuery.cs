using Domain.Behaviors;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Collection.Queries.GetCollectionItems
{
    public record GetCollectionItemsQuery(
        Guid CollectionId
        ) : IRequest<Result<List<CollectionItemDto>>>;
}
