using Application.Product.Commands.Delete;
using Domain.Behaviors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.ProductVariant.Commands.Delete
{
    public record DeleteVariantCommand(
        Guid ProductId
    ) : IRequest<Result<DeleteVariantResponse>>;
}
