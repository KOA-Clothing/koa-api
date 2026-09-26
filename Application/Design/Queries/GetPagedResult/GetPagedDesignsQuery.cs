using Domain.Behaviors;
using Domain.Models;
using Domain.Models.Filters;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Design.Queries.GetPagedResult
{
    public record GetPagedDesignsQuery(
        int PageIndex,
        int PageSize,
        string search,
        DesignFilter filter
    ) : IRequest<Result<PaginatedData<DesignDto>>>;
}
