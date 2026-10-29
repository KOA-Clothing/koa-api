using Application.Category.Commands.ToggleActiveStatus;
using Domain.Behaviors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Product.Commands.ToggleActiveStatus
{
    public record ToggleProductActiveStatusCommand(
        Guid ProductId
    ) : IRequest<Result<ToggleProductActiveStatusResponse>>;
}
