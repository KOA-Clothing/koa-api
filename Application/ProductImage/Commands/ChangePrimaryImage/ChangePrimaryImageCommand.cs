using Domain.Behaviors;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.ProductImage.Commands.ChangePrimaryImage
{
    public record ChangePrimaryImageCommand(
        Guid ProductId,
        Guid NewPrimaryImageId
        ) : IRequest<Result<ProductImageDto>>;
}
