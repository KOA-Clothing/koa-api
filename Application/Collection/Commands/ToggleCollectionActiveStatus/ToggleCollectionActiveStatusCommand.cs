using Domain.Behaviors;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Collection.Commands.ToggleCollectionActiveStatus
{
    public record ToggleCollectionActiveStatusCommand(
        Guid CollectionId        
        ) : IRequest<Result<ToggleCollectionActiveStatusResponse>>;
}
