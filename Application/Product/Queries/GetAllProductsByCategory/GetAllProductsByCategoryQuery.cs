using Amazon.Runtime.Internal;
using Domain.Behaviors;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Product.Queries.GetAllProducts
{
    public record GetAllProductsByCategoryQuery(
        Guid CategoryId
        ) : IRequest<Result<List<ProductDto>>>;
}
