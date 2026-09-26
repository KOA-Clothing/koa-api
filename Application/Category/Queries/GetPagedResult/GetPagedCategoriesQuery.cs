using Domain.Behaviors;
using Domain.Models;
using Domain.Models.Filters;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Application.Category.Queries.GetAll
{
    public record GetPagedCategoriesQuery(
        int PageIndex, 
        int PageSize,
        string search,
        CategoryFilter filter
    ) : IRequest<Result<PaginatedData<CategoryDto>>>;
}
