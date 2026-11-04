using Amazon.Runtime.Internal;
using Domain.Behaviors;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Catalogue.Queries.GetProduct
{
    public record GetProductQuery(
        Guid productId
        ) : IRequest<Result<ProductDetailsDto>>;
}
