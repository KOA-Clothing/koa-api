using Amazon.Runtime.Internal;
using Domain.Behaviors;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Catalogue.Queries.GetDiscountedProducts
{
    public record GetDiscountedProductsQuery(
        int pageIndex,
        int pageSize
        ) : IRequest<Result<PaginatedData<ProductCardDto>>>;
}
