using Domain.Behaviors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Collection.Commands.DeleteCollection
{
    public record DeleteCollectionCommand(
        Guid CollectionId
        ) : IRequest<Result<DeleteCollectionResponse>>;
}
