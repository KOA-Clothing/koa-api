using Domain.Behaviors;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Logs.Queries.GetPagedLogsResult
{
    public record GetPagedLogsQuery(
        int PageIndex,
        int PageSize
        ) : IRequest<Result<PaginatedData<LogDto>>>;
}
