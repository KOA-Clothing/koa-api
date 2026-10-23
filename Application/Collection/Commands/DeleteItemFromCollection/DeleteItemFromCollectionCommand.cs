using Domain.Behaviors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Collection.Commands.DeleteItemFromCollection
{
    public record DeleteItemFromCollectionCommand(
        Guid CollectionId,
        Guid ProductId
    ) : IRequest<Result<DeleteItemFromCollectionResponse>>;
}
