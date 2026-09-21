using Domain.Behaviors;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.ProductVariant.Queries.GetPagedResult
{
    public record GetPagedProductVariantsQuery(
        int PageIndex,
        int PageSize,
        string search
    ) : IRequest<Result<PaginatedData<ProductVariantsCollectionDto>>>;
}
