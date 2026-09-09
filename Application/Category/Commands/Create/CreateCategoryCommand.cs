using Domain.Behaviors;
using Domain.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Category.Commands.Create
{
    public record CreateCategoryCommand(
        string Name,
        string? Description,
        string? SizeGuideUrl,
        int SortOrder
        ) : IRequest<Result<CategoryDto>>;
}
