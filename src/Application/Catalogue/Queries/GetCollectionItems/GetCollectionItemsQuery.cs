using Domain.Behaviors;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Catalogue.Queries.GetCollectionItems
{
    public record GetCollectionItemsQuery(
        Guid collectionId
        ) : IRequest<Result<List<ProductCardDto>>>;
}
