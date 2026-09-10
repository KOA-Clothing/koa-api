using Domain.Behaviors;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Design.Queries.GetPagedResult
{
    public record GetPagedDesignsQuery(
        int PageIndex,
        int PageSize,
        string search
    ) : IRequest<Result<PaginatedData<DesignDto>>>;
}
