using Domain.Behaviors;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Category.Commands.ToggleActiveStatus
{
    public record ToggleCategoryActiveStatusCommand(
        Guid CategoryId
        ) : IRequest<Result<ToggleCategoryActiveStatusResponse>>;
}
