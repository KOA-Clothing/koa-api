using Application.Product.Commands.LinkDesign;
using Domain.Behaviors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Product.Commands.UnlinkDesign
{
    public record UnlinkDesignCommand(
        Guid ProductId,
        Guid DesignId
        ) : IRequest<Result<UnlinkDesignResponse>>;
}
