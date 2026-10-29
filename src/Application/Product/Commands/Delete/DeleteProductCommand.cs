using Domain.Behaviors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Product.Commands.Delete
{
    public record DeleteProductCommand(
        Guid ProductId
    ) : IRequest<Result<DeleteProductResponse>>;
}
