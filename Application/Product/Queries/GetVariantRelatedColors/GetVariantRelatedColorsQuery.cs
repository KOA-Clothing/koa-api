using Domain.Behaviors;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Product.Queries.GetVariantRelatedColors
{
    public record GetVariantRelatedColorsQuery(
        Guid ProductId
        ) : IRequest<Result<List<ColorDto>>>;
}
