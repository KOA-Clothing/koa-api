using Application.Product.Commands.ToggleActiveStatus;
using Domain.Behaviors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Product.Commands.ToggleFeaturedstatus
{
    public record ToggleProductFeaturedStatusCommand(
        Guid ProductId
    ) : IRequest<Result<ToggleProductFeaturedStatusResponse>>;
}
