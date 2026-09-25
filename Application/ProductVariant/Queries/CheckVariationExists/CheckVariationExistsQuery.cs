using Domain.Behaviors;
using Domain.Enums;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.ProductVariant.Queries.CheckVariationExists
{
    public record CheckVariationExistsQuery(
        Guid ProductId,
        Guid ColorId,
        ClothingSize Size
    ) : IRequest<Result<CheckVariationExistsResponse>>;
}
