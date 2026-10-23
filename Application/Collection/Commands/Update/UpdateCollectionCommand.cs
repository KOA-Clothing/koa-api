using Domain.Behaviors;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Collection.Commands.Update
{
    public record UpdateCollectionCommand(
        Guid CollectionId,
        string Name,
        string? Description,
        string? CoverImageUrl
        ) : IRequest<Result<CollectionDto>>;
}
