using Domain.Behaviors;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.ProductImage.Queries.GetPagedResult
{
    public record GetPagedProductImagesTableDataQuery(
        int PageIndex,
        int PageSize,
        string search
        ) : IRequest<Result<PaginatedData<ProductImageTableDetailsDto>>>;
}
