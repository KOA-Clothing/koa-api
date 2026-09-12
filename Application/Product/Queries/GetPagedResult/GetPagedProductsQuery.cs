using Domain.Behaviors;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Product.Queries.GetPagedResult
{
    public record GetPagedProductsQuery(
        int PageIndex,
        int PageSize,
        string search
    ) : IRequest<Result<PaginatedData<ProductDto>>>;
}
