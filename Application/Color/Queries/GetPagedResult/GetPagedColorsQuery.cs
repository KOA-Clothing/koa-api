using Domain.Behaviors;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Color.Queries.GetPagedResult
{
    public record GetPagedColorsQuery(
        int PageIndex,
        int PageSize,
        string search
    ) : IRequest<Result<PaginatedData<ColorDto>>>;
}
