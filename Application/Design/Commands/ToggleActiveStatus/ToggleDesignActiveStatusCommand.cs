using Application.Category.Commands.ToggleActiveStatus;
using Domain.Behaviors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Design.Commands.ToggleActiveStatus
{
    public record ToggleDesignActiveStatusCommand(
        Guid DesignId
    ) : IRequest<Result<ToggleDesignActiveStatusResponse>>;
}
