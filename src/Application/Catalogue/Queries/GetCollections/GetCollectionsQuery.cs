using Domain.Behaviors;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Catalogue.Queries.GetAllCollections
{
    public record GetCollectionsQuery() : IRequest<Result<List<CollectionDto>>>;
}
