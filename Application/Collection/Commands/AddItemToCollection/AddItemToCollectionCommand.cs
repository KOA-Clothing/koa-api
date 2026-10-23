using Amazon.Runtime.Internal;
using Domain.Behaviors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Collection.Commands.AddItemToCollection
{
    public record AddItemToCollectionCommand(
        Guid CollectionId,
        Guid ProductId
        ) : IRequest<Result<AddItemToCollectionResponse>>;
}
