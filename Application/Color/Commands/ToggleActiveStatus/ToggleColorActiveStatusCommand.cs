using Domain.Behaviors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Color.Commands.ToggleActiveStatus
{
    public record ToggleColorActiveStatusCommand(
        Guid ColorId
    ) : IRequest<Result<ToggleColorActiveStatusResponse>>;
}
