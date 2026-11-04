using Domain.Behaviors;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Catalogue.Queries.SearchProducts
{
    public record SearchProductsQuery(
        string searchTerm,
        int pageIndex,
        int pageSize
        ) : IRequest<Result<PaginatedData<ProductCardDto>>>;
}
