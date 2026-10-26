using Domain.Behaviors;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Collection.Queries.GetCollectionInfoById
{
    public record GetCollectionInfoByIdQuery(
        Guid CollectionId
        ) : IRequest<Result<CollectionDto>>;
}
