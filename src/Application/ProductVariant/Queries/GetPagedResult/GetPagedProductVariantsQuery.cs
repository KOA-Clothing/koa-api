using Domain.Behaviors;
using Domain.Models;
using Domain.Models.Filters;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.ProductVariant.Queries.GetPagedResult
{
    public record GetPagedProductVariantsQuery(
        int PageIndex,
        int PageSize,
        string search, 
        ProductVariantFilter filter
    ) : IRequest<Result<PaginatedData<ProductVariantsCollectionDto>>>;
}
