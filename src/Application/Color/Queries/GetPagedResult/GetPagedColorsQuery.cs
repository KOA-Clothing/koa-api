using Domain.Behaviors;
using Domain.Models;
using Domain.Models.Filters;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Color.Queries.GetPagedResult
{
    public record GetPagedColorsQuery(
        int PageIndex,
        int PageSize,
        string search,
        ColorFilter filter
    ) : IRequest<Result<PaginatedData<ColorDto>>>;
}
