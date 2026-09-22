using Domain.Behaviors;
using Domain.Enums;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.ProductVariant.Commands.Create
{
    public record CreateVariantCommand(
        Guid ProductId,
        Guid ColorId,
        ClothingSize Size,
        string Sku
    ) : IRequest<Result<ProductVariantDto>>;
}
