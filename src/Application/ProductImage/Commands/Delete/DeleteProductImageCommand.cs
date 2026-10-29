using Domain.Behaviors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.ProductImage.Commands.Delete
{
    public record DeleteProductImageCommand(
        Guid ProductId,
        Guid ProductImageId
        ) : IRequest<Result<DeleteProductImageResponse>>;
}
