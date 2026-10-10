using Domain.Behaviors;
using Domain.Models;
using Domain.Models.Filters;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Inventory.Queries.GetPagedResult
{
    public record GetPagedInventoryQuery(
        int PageIndex,
        int PageSize,
        string search,
        InventoryFilter filter
        ) : IRequest<Result<PaginatedData<InventoryDto>>>;
}
