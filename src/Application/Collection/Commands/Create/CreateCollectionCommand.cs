using Domain.Behaviors;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Collection.Commands.Create
{
    public record CreateCollectionCommand(
        string Name,
        string? Description,
        string? ImageUrl
        ) : IRequest<Result<CollectionDto>>;
}
