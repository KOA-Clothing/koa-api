using Domain.Behaviors;
using Domain.Models;
using Domain.Models.Filters;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Product.Queries.GetPagedResult
{
    public record GetPagedProductsQuery(
        int PageIndex,
        int PageSize,
        string search,
        ProductFilter filter
    ) : IRequest<Result<PaginatedData<ProductDto>>>;
}
