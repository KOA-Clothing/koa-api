using Domain.Behaviors;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Category.Queries.GetAllActive
{
    public record GetAllActiveCategoriesQuery() : IRequest<Result<List<CategoryDto>>>;
}
