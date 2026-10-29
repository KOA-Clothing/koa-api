using Domain.Behaviors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Product.Commands.LinkDesign
{
    public record LinkDesignCommand(
        Guid ProductId,
        Guid DesignId
        ) : IRequest<Result<LinkDesignResponse>>;
}
