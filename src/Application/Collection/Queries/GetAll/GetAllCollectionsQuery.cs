using Domain.Behaviors;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Collection.Queries.GetAll
{
    /// <summary>
    /// One page of collections for the admin grid. `PageIndex` is 1-based and
    /// `Search` matches name/description — the same contract every other paged
    /// admin list in this API follows.
    /// </summary>
    public record GetAllCollectionsQuery(
        int PageIndex,
        int PageSize,
        string Search
    ) : IRequest<Result<PaginatedData<CollectionDto>>>;
}
