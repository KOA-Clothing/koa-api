using Domain.Behaviors;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.ProductImage.Commands.Create
{
    public record CreateProductImageCommand(
        Guid ProductId,
        Guid? ColorId,
        string ImageUrl,
        string? AltText
        ) : IRequest<Result<ProductImageDto>>;
}
