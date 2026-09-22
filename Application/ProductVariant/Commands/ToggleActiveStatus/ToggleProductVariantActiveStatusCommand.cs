using Application.Product.Commands.ToggleActiveStatus;
using Domain.Behaviors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.ProductVariant.Commands.ToggleActiveStatus
{
    public record ToggleProductVariantActiveStatusCommand(
        Guid VariantId
    ) : IRequest<Result<ToggleProductVariantActiveStatusResponse>>;
}
